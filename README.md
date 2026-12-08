# ExaFinal_SandovalRamos — API de Gestión de Gimnasio (`GimnasioDB`)

API RESTful desarrollada en .NET con Entity Framework Core (mapeo desde base de datos existente mediante `Scaffold-DbContext`), SQL Server, Patrón Repositorio genérico, autenticación stateless con JWT basada en roles (`ADMIN`, `ENTRENADOR`, `SOCIO`) y manejo centralizado de excepciones mediante middleware.

## Características principales
- **Persistencia con Entity Framework Core:** Mapeo de entidades desde `GimnasioDB` y patrón Repositorio genérico (`IRepository<T>` y `Repository<T>`).
- **Seguridad con JWT y roles:** Autenticación sin estado mediante tokens Bearer y restricción de rutas por rol (`ADMIN`, `ENTRENADOR`, `SOCIO`).
- **Manejo centralizado de errores:** Middleware global para capturar errores y responder de forma uniforme.
- **Gestión del gimnasio:** Endpoints para autenticación, socios, entrenadores, membresías y asistencias.

## Requisitos previos
- .NET SDK instalado
- SQL Server y SQL Server Management Studio (SSMS)
- Git instalado
- Postman para pruebas y documentación de endpoints

## Instalación y configuración

### 1. Crear la base de datos en SQL Server
1. Abre SQL Server Management Studio (SSMS) y conéctate a tu instancia de SQL Server.
2. Abre y ejecuta el script `script-bdgym.sql` para crear la base de datos `GimnasioDB` y sus tablas.

### 2. Configurar conexión y JWT
1. Abre `appsettings.json` en la raíz del proyecto.
2. Configura la cadena de conexión (`ConnectionStrings`) hacia tu servidor SQL Server y `GimnasioDB`.
3. Revisa la configuración de JWT (clave secreta, emisor, audiencia y expiración) según tu entorno.

### 3. Restaurar, compilar y ejecutar
En una terminal dentro de la carpeta raíz del proyecto, ejecuta:

dotnet restore
dotnet build
dotnet run

La API iniciará en los puertos configurados (y mostrará Swagger/OpenAPI si está habilitado en desarrollo).

## Estructura del proyecto
- `Controllers/`: `AuthController.cs`, `SociosController.cs`, `EntrenadoresController.cs`, `MembresiasController.cs`, `AsistenciasController.cs`
- `Datos/`: contexto de Entity Framework Core
- `Entidades/`: clases mapeadas desde `GimnasioDB` (`Socio.cs`, `Entrenadore.cs`, `Membresia.cs`, `Asistencia.cs`, entre otras)
- `Repositorios/`: `IRepository.cs` y `Repository.cs`
- `Program.cs`: registro de servicios, EF Core, repositorios, JWT y pipeline de middleware
- `appsettings.json`: configuración de conexión y JWT
- `script-bdgym.sql`: script de creación de base de datos

## Roles y rutas principales
- `POST /api/auth/login`: autenticación y generación de token JWT.
- `ADMIN`: gestión de socios (`api/socios`), entrenadores (`api/entrenadores`), membresías (`api/membresias`) y asistencias (`api/asistencias`).
- `ENTRENADOR`: acceso a `api/asistencias` (y rutas habilitadas para el rol).
- `SOCIO`: rol configurado en JWT y autorización de rutas.

Para rutas protegidas, envía en el encabezado:
`Authorization: Bearer <TOKEN_JWT>`

## Pruebas en Postman
1. Realiza una petición `POST` al endpoint de login para obtener el token JWT.
2. Agrega el encabezado `Authorization: Bearer <TOKEN_JWT>` en las peticiones protegidas.
3. Ejecuta las pruebas `GET`, `POST`, `PUT` y `DELETE` y verifica:
   - `200 OK` / `204 NoContent` en operaciones válidas.
   - `401 Unauthorized` si falta el token o es inválido.
   - `403 Forbidden` si el rol del token no tiene permiso en la ruta.
   - `400 Bad Request` o `404 Not Found` cuando el registro no existe o los datos son inválidos.

## Autor
- **Autor:** Sandoval Ramos Randy Gustavo
- **Proyecto:** `ExaFinal_SandovalRamos`