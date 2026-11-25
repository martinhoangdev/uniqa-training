# Build
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src
COPY global.json Directory.Build.props Directory.Packages.props .editorconfig ./
COPY src/UsersApi.Api/UsersApi.Api.csproj src/UsersApi.Api/
COPY src/UsersApi.Core/UsersApi.Core.csproj src/UsersApi.Core/
COPY src/UsersApi.Infrastructure/UsersApi.Infrastructure.csproj src/UsersApi.Infrastructure/
RUN dotnet restore src/UsersApi.Api/UsersApi.Api.csproj
COPY src/ src/
RUN dotnet publish src/UsersApi.Api/UsersApi.Api.csproj -c Release -o /app --no-restore

# Run as the non-root user that the aspnet image provides
FROM mcr.microsoft.com/dotnet/aspnet:9.0
WORKDIR /app
COPY --from=build /app .
USER app
ENV ASPNETCORE_HTTP_PORTS=8080
EXPOSE 8080
ENTRYPOINT ["dotnet", "UsersApi.Api.dll"]
