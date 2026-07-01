# See https://aka.ms/customizecontainer to learn how to customize your debug container and how Visual Studio uses this Dockerfile to build your images for faster debugging.

# This stage is used when running from VS in fast mode (Default for Debug configuration)
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
USER $APP_UID
WORKDIR /app
EXPOSE 8080
EXPOSE 8081


# This stage is used to build the service project
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["BeerCounter.Api/BeerCounter.Api.csproj", "BeerCounter.Api/"]
COPY ["BeerCounter.Application/BeerCounter.Application.csproj", "BeerCounter.Application/"]
COPY ["BeerCounter.Contracts/BeerCounter.Contracts.csproj", "BeerCounter.Contracts/"]
COPY ["BeerCounter.Domain/BeerCounter.Domain.csproj", "BeerCounter.Domain/"]
COPY ["BeerCounter.Infrastructure/BeerCounter.Infrastructure.csproj", "BeerCounter.Infrastructure/"]
RUN dotnet restore "./BeerCounter.Api/BeerCounter.Api.csproj"
COPY . .
WORKDIR "/src/BeerCounter.Api"
RUN dotnet build "./BeerCounter.Api.csproj" -c $BUILD_CONFIGURATION -o /app/build

# This stage is used to publish the service project to be copied to the final stage
FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./BeerCounter.Api.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

# This stage is used in production or when running from VS in regular mode (Default when not using the Debug configuration)
FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "BeerCounter.Api.dll"]