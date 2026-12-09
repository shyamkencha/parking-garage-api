FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY Directory.Build.props ./
COPY src/ParkingGarage.Web/*.csproj src/ParkingGarage.Web/
RUN dotnet restore src/ParkingGarage.Web/ParkingGarage.Web.csproj

COPY src/ParkingGarage.Web/ src/ParkingGarage.Web/
RUN dotnet publish src/ParkingGarage.Web/ParkingGarage.Web.csproj \
    --configuration Release --no-restore --output /app

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
COPY --from=build /app .

ENV ASPNETCORE_URLS=http://+:8080 \
    ASPNETCORE_ENVIRONMENT=Production
EXPOSE 8080
USER $APP_UID
ENTRYPOINT ["dotnet", "ParkingGarage.Web.dll"]
