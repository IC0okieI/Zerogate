#!/usr/bin/env bash
set -euo pipefail

# Run from any directory; resolve the solution root from this script's location.
ROOT="$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)"
DATA_PROJECT="$ROOT/src/Zerogate.Data/Zerogate.Data.csproj"
STARTUP_PROJECT="$ROOT/src/Zerogate.API/Zerogate.API.csproj"
MIGRATIONS_DIR="$ROOT/src/Zerogate.Data/Migrations"

SCRIPT_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
ENV_FILE="$(dirname "$STARTUP_PROJECT")/.env"

if [[ ! -f "$ENV_FILE" ]]; then
  echo "Missing .env file: $ENV_FILE"
  exit 1
fi

set -a
source "$ENV_FILE"
set +a

: "${MYSQL_HOST:?Missing MYSQL_HOST in .env}"
: "${MYSQL_PORT:?Missing MYSQL_PORT in .env}"
: "${MYSQL_DATABASE:?Missing MYSQL_DATABASE in .env}"
: "${MYSQL_USERNAME:?Missing MYSQL_USERNAME in .env}"
: "${MYSQL_PASSWORD:?Missing MYSQL_PASSWORD in .env}"

# Skip confirmation when called with -f (force)
if [[ "${1:-}" != "-f" ]]; then
  echo "WARNING: This will permanently delete all data in the configured MySQL database and all migration files."
  read -r -p "Type RESET to continue: " CONFIRM
  if [[ "$CONFIRM" != "RESET" ]]; then
    echo "Cancelled."
    exit 1
  fi
else
  echo "Force mode enabled. Skipping confirmation."
fi

dotnet tool list --global | grep -q 'dotnet-ef' || dotnet tool install --global dotnet-ef

if command -v mysql >/dev/null 2>&1; then
  MYSQL_CLIENT="mysql"
elif command -v mariadb >/dev/null 2>&1; then
  MYSQL_CLIENT="mariadb"
else
  echo "MySQL client not found. Install mysql-client (or mariadb-client) and try again."
  exit 1
fi

MYSQL_CMD=(
  "$MYSQL_CLIENT"
  --protocol=TCP
  --host="$MYSQL_HOST"
  --port="$MYSQL_PORT"
  --user="$MYSQL_USERNAME"
  --database="$MYSQL_DATABASE"
)

# Clear the schema without dropping the database.
VIEWS="$(MYSQL_PWD="$MYSQL_PASSWORD" "${MYSQL_CMD[@]}" \
  --batch --skip-column-names \
  -e "SELECT table_name FROM information_schema.views WHERE table_schema = DATABASE();")"

TABLES="$(MYSQL_PWD="$MYSQL_PASSWORD" "${MYSQL_CMD[@]}" \
  --batch --skip-column-names \
  -e "SELECT table_name FROM information_schema.tables WHERE table_schema = DATABASE() AND table_type = 'BASE TABLE';")"

DROP_SQL="SET FOREIGN_KEY_CHECKS = 0;"
while IFS= read -r view; do
  [[ -z "$view" ]] && continue
  escaped="${view//\`/\`\`}"
  DROP_SQL+=" DROP VIEW IF EXISTS \`$escaped\`;"
done <<< "$VIEWS"
while IFS= read -r table; do
  [[ -z "$table" ]] && continue
  escaped="${table//\`/\`\`}"
  DROP_SQL+=" DROP TABLE IF EXISTS \`$escaped\`;"
done <<< "$TABLES"
DROP_SQL+=" SET FOREIGN_KEY_CHECKS = 1;"

MYSQL_PWD="$MYSQL_PASSWORD" "${MYSQL_CMD[@]}" -e "$DROP_SQL"


rm -rf "$MIGRATIONS_DIR"
mkdir -p "$MIGRATIONS_DIR"

dotnet ef migrations add InitialCreate \
  --project "$DATA_PROJECT" \
  --startup-project "$STARTUP_PROJECT" \
  --output-dir Migrations

dotnet ef database update \
  --project "$DATA_PROJECT" \
  --startup-project "$STARTUP_PROJECT"

echo "MySQL database reset complete."