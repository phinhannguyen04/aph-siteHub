# Stage 1: build the React app.
FROM node:24-alpine AS ui
WORKDIR /app
COPY src/APH.SiteHub.Ui/package.json src/APH.SiteHub.Ui/package-lock.json ./
RUN npm ci
COPY src/APH.SiteHub.Ui ./
RUN npm run build

# Stage 2: publish the YARP gateway.
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /source
COPY global.json Directory.Build.props ./
COPY src/APH.SiteHub.ServiceDefaults/APH.SiteHub.ServiceDefaults.csproj src/APH.SiteHub.ServiceDefaults/
COPY src/APH.SiteHub.Gateway/APH.SiteHub.Gateway.csproj src/APH.SiteHub.Gateway/
RUN dotnet restore src/APH.SiteHub.Gateway/APH.SiteHub.Gateway.csproj
COPY src/APH.SiteHub.ServiceDefaults src/APH.SiteHub.ServiceDefaults
COPY src/APH.SiteHub.Gateway src/APH.SiteHub.Gateway
RUN dotnet publish src/APH.SiteHub.Gateway/APH.SiteHub.Gateway.csproj -c Release --no-restore -o /app /p:UseAppHost=false

# Static single-page app. YARP also forwards /api and /health to the backend service (see GatewayExtensions.cs).
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
USER root
RUN apt-get update && apt-get install -y --no-install-recommends curl && rm -rf /var/lib/apt/lists/*
WORKDIR /app
COPY --from=build /app .
COPY --from=ui /app/dist ./wwwroot
ENV ASPNETCORE_ENVIRONMENT=Production ASPNETCORE_URLS=http://+:3000 BACKEND_URL=http://backend:3000
EXPOSE 3000
USER $APP_UID
ENTRYPOINT ["dotnet", "APH.SiteHub.Gateway.dll"]
