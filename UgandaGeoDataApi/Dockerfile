#See https://aka.ms/customizecontainer to learn how to customize your debug container and how Visual Studio uses this Dockerfile to build your images for faster debugging.

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
USER app
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["UgandaGeoDataApi/UgandaGeoDataApi.csproj", "UgandaGeoDataApi/"]
RUN dotnet restore "./UgandaGeoDataApi/UgandaGeoDataApi.csproj"
COPY . .
WORKDIR "/src/UgandaGeoDataApi"
RUN dotnet build "./UgandaGeoDataApi.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./UgandaGeoDataApi.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
# Trust the proxy's X-Forwarded-* headers so the app knows the request came in over HTTPS.
ENV ASPNETCORE_FORWARDEDHEADERS_ENABLED=true
ENTRYPOINT ["dotnet", "UgandaGeoDataApi.dll"]