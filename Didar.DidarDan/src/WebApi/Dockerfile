# See https://aka.ms/customizecontainer to learn how to customize your debug container and how Visual Studio uses this Dockerfile to build your images for faster debugging.

# This stage is used when running from VS in fast mode (Default for Debug configuration)
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
USER $APP_UID
WORKDIR /app

EXPOSE 8081


# This stage is used to build the service project
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src

RUN dotnet nuget add source \
    http://94.182.87.155:8081/repository/nuget-group \
    --name Nexus \
    --username admin \
    --password didaradmin \
    --store-password-in-clear-text \
    --allow-insecure-connections


COPY ["Didar.DidarDan/Directory.Packages.props", "Didar.DidarDan/"]
COPY ["Didar.DidarDan/Directory.Build.props", "Didar.DidarDan/"]
COPY ["Didar.DidarDan/src/WebApi/WebApi.csproj", "Didar.DidarDan/src/WebApi/"]
COPY ["Didar.DidarDan/src/Application/Application.csproj", "Didar.DidarDan/src/Application/"]
COPY ["Didar.DidarDan/src/Infrastructure/Infrastructure.csproj", "Didar.DidarDan/src/Infrastructure/"]
COPY ["Didar.DidarDan/src/Domain/Domain.csproj", "Didar.DidarDan/src/Domain/"]
RUN dotnet restore "./Didar.DidarDan/src/WebApi/WebApi.csproj"
COPY . .
WORKDIR "/src/Didar.DidarDan/src/WebApi"
RUN dotnet build "./WebApi.csproj" -c $BUILD_CONFIGURATION -o /app/build

# This stage is used to publish the service project to be copied to the final stage
FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./WebApi.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

# This stage is used in production or when running from VS in regular mode (Default when not using the Debug configuration)
FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "WebApi.dll"]