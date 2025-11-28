#See https://aka.ms/containerfastmode to understand how Visual Studio uses this Dockerfile to build your images for faster debugging.

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 8080

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["Storia.Analytics.Api.csproj", "."]
RUN dotnet restore "./Storia.Analytics.Api.csproj"
COPY . .
WORKDIR "/src/."
RUN dotnet build "Storia.Analytics.Api.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "Storia.Analytics.Api.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "Storia.Analytics.Api.dll"]
