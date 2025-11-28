# Stage 1: Build Environment
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /source

# Copia toda a solução e os projetos
COPY src/ ./src/

WORKDIR /source/src
RUN dotnet restore "Storia-API.sln"

# Publica a aplicação
WORKDIR /source/src/API
RUN dotnet publish -c Release -o /app/publish --no-restore
