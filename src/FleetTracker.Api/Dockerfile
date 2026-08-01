# ---------- Build stage ----------
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

# Copy all csproj files and restore (layer caching)
COPY src/FleetTracker.Domain/FleetTracker.Domain.csproj src/FleetTracker.Domain/
COPY src/FleetTracker.Application/FleetTracker.Application.csproj src/FleetTracker.Application/
COPY src/FleetTracker.Infrastructure/FleetTracker.Infrastructure.csproj src/FleetTracker.Infrastructure/
COPY src/FleetTracker.Api/FleetTracker.Api.csproj src/FleetTracker.Api/

RUN dotnet restore src/FleetTracker.Api/FleetTracker.Api.csproj

# Copy everything else and build
COPY src/ ./src/
WORKDIR /src/src/FleetTracker.Api
RUN dotnet publish -c Release -o /app/publish /p:UseAppHost=false

# ---------- Runtime stage ----------
FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS runtime
WORKDIR /app
COPY --from=build /app/publish ./
EXPOSE 8080
ENTRYPOINT ["dotnet", "FleetTracker.Api.dll"]