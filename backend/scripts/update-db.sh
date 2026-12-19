#!/usr/bin/env bash
set -euo pipefail

# Run from any directory; resolve the solution root from this script's location.
ROOT="$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)"
DATA_PROJECT="$ROOT/src/Zerogate.Data/Zerogate.Data.csproj"
STARTUP_PROJECT="$ROOT/src/Zerogate.API/Zerogate.API.csproj"
ENV_FILE="$(dirname "$STARTUP_PROJECT")/.env"

if [[ $# -lt 1 || -z "${1// }" ]]; then
  echo "Usage: ./scripts/update-db.sh MigrationName"
  echo "Example: ./scripts/update-db.sh AddRefreshTokenTable"
  exit 2
fi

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

dotnet tool list --global | grep -q 'dotnet-ef' || dotnet tool install --global dotnet-ef

dotnet ef migrations add "$1" \
  --project "$DATA_PROJECT" \
  --startup-project "$STARTUP_PROJECT"

dotnet ef database update \
  --project "$DATA_PROJECT" \
  --startup-project "$STARTUP_PROJECT"

echo "Database migrations applied."
