# Etapa 1 — Build: compilar el proyecto
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build

# Carpeta de trabajo dentro del contenedor
WORKDIR /app

# Copia el archivo del proyecto para restaurar dependencias
COPY *.csproj ./

# Restaura los paquetes NuGet
RUN dotnet restore

# Copia todo el código fuente
COPY . ./

# Compila y publica en modo Release en la carpeta /out
RUN dotnet publish -c Release -o out

# Etapa 2 — Runtime: imagen más liviana solo para ejecutar
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime

# Carpeta de trabajo dentro del contenedor
WORKDIR /app

# Copia los archivos compilados de la etapa anterior
COPY --from=build /app/out .

# Puerto que expone la API
EXPOSE 8080

# URL donde escucha la app (HTTP sin HTTPS)
ENV ASPNETCORE_URLS=http://+:8080

# Ambiente de ejecución (Development activa Swagger)
ENV ASPNETCORE_ENVIRONMENT=Development

# Comando para iniciar la app
ENTRYPOINT ["dotnet", "Swagger.dll"]