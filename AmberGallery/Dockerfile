FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
WORKDIR /app
EXPOSE 8080

# This stage is used to build the service project
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["AmberGallery/AmberGallery.csproj", "AmberGallery/"]
RUN dotnet restore "./AmberGallery/AmberGallery.csproj"
COPY . .
WORKDIR "/src/AmberGallery"
RUN dotnet build "./AmberGallery.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./AmberGallery.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app

# Copy app
COPY --from=publish /app/publish .

# 🔧 FIX PERMISSIONS
USER root
RUN mkdir -p /app/wwwroot/Images \
    && chown -R 775 /app/wwwroot/Images \
    && chown -R app:app /app

# Drop privileges again
USER app

ENTRYPOINT ["dotnet", "AmberGallery.dll"]
