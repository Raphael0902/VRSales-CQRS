# Use the official ASP.NET Core runtime image as a base
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 8080

# Use the official .NET SDK image to build the app
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["API.Ml.Inference.csproj", "."]
RUN dotnet restore "./API.Ml.Inference.csproj"
COPY . .
WORKDIR "/src/."
RUN dotnet build "API.Ml.Inference.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "API.Ml.Inference.csproj" -c Release -o /app/publish

# Build runtime image
FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "API.Ml.Inference.dll"]
