
# Build stage
FROM mcr.microsoft.com/dotnet/sdk:11.0 AS build

WORKDIR /src

# Copy backend source code
COPY backend/ ./backend/

# Restore dependencies
WORKDIR /src/backend

RUN dotnet restore Selskabslojer.Api/Selskabslojer.Api.csproj

# Publish API
RUN dotnet publish Selskabslojer.Api/Selskabslojer.Api.csproj \
    --configuration Release \
    --output /app/publish \
    --no-restore

# Runtime stage
FROM mcr.microsoft.com/dotnet/aspnet:11.0 AS final

WORKDIR /app

COPY --from=build /app/publish .

ENV ASPNETCORE_HTTP_PORTS=8080

EXPOSE 8080

ENTRYPOINT ["dotnet", "Selskabslojer.Api.dll"]
