# Etapa 1: Build
#Imagen del SDK
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copiamos el .csproj primero (para cachear dependencias)
COPY asirea-api.csproj ./
RUN dotnet restore

# Copia el resto del código y compilamos
COPY . ./
RUN dotnet publish -c Release -o /app/publish

# ── Etapa 2: Runtime ─────────────────────────────────────────
# Imagen mucho más ligera, solo para ejecutar (no compilar)
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app

COPY --from=build /app/publish .

# Forzamos HTTP en el puerto 8080
ENV ASPNETCORE_URLS=http://+:8080
#ENV ASPNETCORE_ENVIRONMENT=Development

# Puerto que expone la API
EXPOSE 8080

ENTRYPOINT ["dotnet", "asirea-api.dll"]