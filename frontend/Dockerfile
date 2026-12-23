
# Build stage
FROM node:22-alpine AS build
WORKDIR /app

COPY frontend/package*.json ./
RUN npm ci

COPY frontend/ ./

RUN npm run build

# Runtime stage
FROM nginx:alpine AS final

COPY --from=build /app/dist/Zerogate/browser/ /usr/share/nginx/html/

COPY frontend/nginx.conf /etc/nginx/conf.d/default.conf

EXPOSE 80

CMD ["nginx", "-g", "daemon off;"]
