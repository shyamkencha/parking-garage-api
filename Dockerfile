FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Restore first, so this layer is cached until a project file changes.
COPY Directory.Build.props ParkingGarage.slnx ./
COPY src/ParkingGarage.Domain/*.csproj src/ParkingGarage.Domain/
COPY src/ParkingGarage.Application/*.csproj src/ParkingGarage.Application/
COPY src/ParkingGarage.Infrastructure/*.csproj src/ParkingGarage.Infrastructure/
COPY src/ParkingGarage.Api/*.csproj src/ParkingGarage.Api/
RUN dotnet restore src/ParkingGarage.Api/ParkingGarage.Api.csproj

COPY src/ src/
RUN dotnet publish src/ParkingGarage.Api/ParkingGarage.Api.csproj \
    --configuration Release --no-restore --output /app

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
COPY --from=build /app .

ENV ASPNETCORE_URLS=http://+:8080 \
    ASPNETCORE_ENVIRONMENT=Production
EXPOSE 8080
USER $APP_UID
ENTRYPOINT ["dotnet", "ParkingGarage.Api.dll"]
