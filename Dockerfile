# Builds the image of the API, so the application runs with Docker alone (no .NET SDK on the machine).
# The build context is the repository root, because the solution has several projects (Api references Domain).
# Used by the service api in docker-compose.yml: docker compose up --build.

# Stage 1: build with the full SDK.
FROM mcr.microsoft.com/dotnet/sdk:11.0 AS build
WORKDIR /src
# The project files are copied before the code, so the restored packages stay in a cached layer
# and are not restored again after every change of the code.
COPY src/FurnitureConfigurator3D.Domain/FurnitureConfigurator3D.Domain.csproj src/FurnitureConfigurator3D.Domain/
COPY src/FurnitureConfigurator3D.Api/FurnitureConfigurator3D.Api.csproj src/FurnitureConfigurator3D.Api/
RUN dotnet restore src/FurnitureConfigurator3D.Api/FurnitureConfigurator3D.Api.csproj
COPY src/ src/
RUN dotnet publish src/FurnitureConfigurator3D.Api/FurnitureConfigurator3D.Api.csproj -c Release -o /app/publish --no-restore

# Stage 2: run with the smaller ASP.NET Core runtime image; only the published files are taken from stage 1.
FROM mcr.microsoft.com/dotnet/aspnet:11.0 AS runtime
WORKDIR /app
COPY --from=build /app/publish .
# The base image already sets HTTP_PORTS=8080, so the application listens on port 8080 inside the container
# (docker-compose.yml maps it to 5090 on the host).
EXPOSE 8080
# Runs the application as the non-root user of the base image.
USER $APP_UID
ENTRYPOINT ["dotnet", "FurnitureConfigurator3D.Api.dll"]
