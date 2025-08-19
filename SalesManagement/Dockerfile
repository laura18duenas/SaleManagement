# Etapa 1: Build
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build

# Establecer el directorio de trabajo
WORKDIR /src

# Copiar el archivo del proyecto
COPY SalesManagement.csproj ./

# Restaurar dependencias
RUN dotnet restore "SalesManagement.csproj"

# Copiar todo el código fuente
COPY . .

# Compilar y publicar la aplicación
RUN dotnet build "SalesManagement.csproj" -c Release -o /app/build
RUN dotnet publish "SalesManagement.csproj" -c Release -o /app/publish --no-restore

# Etapa 2: Runtime
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime

# Establecer el directorio de trabajo
WORKDIR /app

# Copiar los archivos publicados desde la etapa de build
COPY --from=build /app/publish .

# Exponer el puerto
EXPOSE 8080

# Punto de entrada
ENTRYPOINT ["dotnet", "SalesManagement.dll"]