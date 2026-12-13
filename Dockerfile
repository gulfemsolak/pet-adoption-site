# syntax=docker/dockerfile:1

# ---- Build stage: restore and publish the web app ----
# sdk:10.0 ships SDK 10.0.405, which satisfies global.json (10.0.404, rollForward latestFeature).
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /source

# Copy only the project files first so the restore layer is cached
# until a dependency changes.
COPY global.json ./
COPY src/PetAdoption.Core/PetAdoption.Core.csproj src/PetAdoption.Core/
COPY src/PetAdoption.Api/PetAdoption.Api.csproj src/PetAdoption.Api/
RUN dotnet restore src/PetAdoption.Api/PetAdoption.Api.csproj

COPY src/ src/
RUN dotnet publish src/PetAdoption.Api/PetAdoption.Api.csproj \
    --configuration Release \
    --no-restore \
    --output /app/publish \
    -p:UseAppHost=false

# ---- Runtime stage: ASP.NET Core runtime only, non-root ----
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app

ENV ASPNETCORE_URLS=http://+:8080

# Version reported by /health (PET-7). CI passes the commit SHA:
#   docker build --build-arg APP_VERSION=<sha> -t pet-adoption-api:<sha> .
ARG APP_VERSION=dev
ENV APP_VERSION=$APP_VERSION

# SqliteApplicationStore writes App_Data/applications.db, so the folder must
# exist and belong to the non-root "app" user (also used as the volume mount).
RUN mkdir -p /app/App_Data && chown "$APP_UID:$APP_UID" /app/App_Data

COPY --from=build /app/publish .

USER $APP_UID
EXPOSE 8080
ENTRYPOINT ["dotnet", "PetAdoption.Api.dll"]
