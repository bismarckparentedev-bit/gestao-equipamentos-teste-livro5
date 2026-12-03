# backend/Dockerfile
# Estágio 1: build com SDK
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY src/GestaoEquipamentos.Api/*.csproj src/GestaoEquipamentos.Api/
RUN dotnet restore src/GestaoEquipamentos.Api
COPY . .
RUN dotnet publish src/GestaoEquipamentos.Api -c Release -o /app/publish
# Estágio 2: runtime enxuto
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
# curl: usado pelo healthcheck do Capítulo 5 (a imagem aspnet não o inclui)
RUN apt-get update && apt-get install -y --no-install-recommends curl \
    && rm -rf /var/lib/apt/lists/*
WORKDIR /app
COPY --from=build /app/publish .
EXPOSE 8080
ENTRYPOINT ["dotnet", "GestaoEquipamentos.Api.dll"]
