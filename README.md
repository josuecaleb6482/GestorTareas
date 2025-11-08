# Gestor de Tareas - Aplicación Web

## Descripción
Aplicación web para gestionar tareas con estados (Pendiente, En progreso, Completada), historial de cambios y borrado lógico.

## Tecnologías Utilizadas
- Backend: .NET 9, ASP.NET Core Web API
- Frontend: Blazor Server con MudBlazor
- Base de Datos: SQL Server con Stored Procedures
- ORM: Dapper
- Logging: Serilog
- Arquitectura: Clean Architecture (Domain, Application, Infrastructure, API, Cliente)

## Estructura del Proyecto
```
GestorTareas/
 GestorTareas.Api/          # API REST
 GestorTareas.Cliente/      # Frontend Blazor
 GestorTareas.Application/  # Lógica de negocio
 GestorTareas.Domain/       # Entidades
 GestorTareas.Infrastructure/ # Repositorios y acceso a datos
 GestorTareas.Shared/       # DTOs compartidos
 scripts_db/                # Scripts SQL
```

## Instalación y Configuración

### Prerrequisitos
- .NET 9 SDK
- SQL Server 2019+ o LocalDB
- Visual Studio 2022 o VS Code

### Pasos de instalación
1. **Clonar el repositorio**
```sh
git clone https://github.com/josuecaleb6482/GestorTareas
cd GestorTareas
```
2. **Configurar Base de Datos**
```sh
# Ejecutar scripts en orden:
sqlcmd -S (localdb)\mssqllocaldb -i scripts_db/script_inicial.sql
```
3. **Actualizar cadena de conexión**
```
// GestorTareas.Api/appsettings.json
"ConnectionStrings": {
  "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=GestorTareasDB;..."
}
```
4. **Ejecutar la aplicación**
```sh
cd GestorTareas.Api
dotnet run

cd GestorTareas.Cliente
dotnet run
```
5. **Acceder a la aplicación**
- Cliente: https://localhost:7001
- API: https://localhost:7031/swagger

## Características Implementadas
- Listar tareas con estado
- Crear tareas nuevas
- Actualizar estado de tareas
- Eliminar tareas (borrado lógico)
- Historial de cambios
- Logging con Serilog
- Confirmaciones y notificaciones visuales

## Decisiones Técnicas
- Stored Procedures para operaciones principales
- Blazor Server para UI moderna y rápida
- Clean Architecture para mantenibilidad

## Autor
Josue Florez

