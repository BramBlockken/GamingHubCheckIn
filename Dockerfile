# Bouwt de frontend en de API samen in één container.

FROM node:24-alpine AS web
WORKDIR /web
COPY web/package.json web/package-lock.json ./
RUN npm ci --no-audit --no-fund
COPY web/ ./
ARG VITE_DEMO=false
ENV VITE_DEMO=$VITE_DEMO
RUN npm run build

FROM mcr.microsoft.com/dotnet/sdk:11.0 AS api
WORKDIR /repo
COPY src/ src/
RUN dotnet publish src/GamingHubCheckIn.Api -c Release -o /out

FROM mcr.microsoft.com/dotnet/aspnet:11.0
WORKDIR /app
COPY --from=api /out ./
COPY --from=web /web/dist ./wwwroot
ENV ASPNETCORE_HTTP_PORTS=8080
EXPOSE 8080
# Geen root in de container
USER $APP_UID
ENTRYPOINT ["dotnet", "GamingHubCheckIn.Api.dll"]
