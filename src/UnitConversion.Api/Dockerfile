# syntax=docker/dockerfile:1.6
ARG DOTNET_VERSION=10.0

FROM mcr.microsoft.com/dotnet/sdk:${DOTNET_VERSION} AS build
WORKDIR /src

COPY Directory.Build.props Directory.Packages.props ./
COPY src/UnitConversion.Domain/        ./src/UnitConversion.Domain/
COPY src/UnitConversion.Application/   ./src/UnitConversion.Application/
COPY src/UnitConversion.Infrastructure/./src/UnitConversion.Infrastructure/
COPY src/UnitConversion.Api/           ./src/UnitConversion.Api/

RUN dotnet restore src/UnitConversion.Api/UnitConversion.Api.csproj
RUN dotnet publish src/UnitConversion.Api/UnitConversion.Api.csproj \
    -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:${DOTNET_VERSION} AS runtime
WORKDIR /app
COPY --from=build /app/publish .

ENV ASPNETCORE_ENVIRONMENT=Production \
    ASPNETCORE_URLS=http://+:8080 \
    DOTNET_RUNNING_IN_CONTAINER=true

EXPOSE 8080
USER app

HEALTHCHECK --interval=30s --timeout=5s --start-period=10s --retries=3 \
    CMD wget -qO- http://localhost:8080/health/live || exit 1

ENTRYPOINT ["dotnet", "UnitConversion.Api.dll"]
