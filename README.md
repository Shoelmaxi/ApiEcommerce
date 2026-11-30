# ApiEcommerce

API REST para gestionar categorías, productos y usuarios. Está hecha con ASP.NET Core 8, Entity Framework Core, SQL Server, ASP.NET Core Identity y autenticación JWT.

## Requisitos

- [SDK de .NET 8](https://dotnet.microsoft.com/download/dotnet/8.0)
- [Docker](https://docs.docker.com/get-docker/) con Docker Compose
- Puertos `1433` (SQL Server) y `5140` (API) libres
- Herramienta de Entity Framework Core:

```bash
dotnet tool install --global dotnet-ef --version 9.0.5
```

Se usa la versión 9.0.5 porque el proyecto usa los paquetes de Entity Framework Core 9.0.5, que funcionan sobre .NET 8. Si ya tienes `dotnet-ef` 9, puedes omitir la instalación.

En Mac con chip Apple, la imagen de SQL Server 2022 es solo para `amd64`, así que Docker debe emularla (por ejemplo, con la opción de Rosetta de Docker Desktop). El proyecto solo se ha probado en Linux.

## Instalación

Ejecuta todos los comandos desde la raíz del repositorio, donde está `ApiEcommerce.sln`.

### 1. Clonar el proyecto

```bash
git clone https://github.com/Shoelmaxi/ApiEcommerce.git
cd ApiEcommerce
```

### 2. Definir la contraseña de SQL Server

El repositorio no incluye contraseñas ni claves: cada persona usa las suyas.

Crea el archivo `ApiEcommerce/.env` con este contenido:

```ini
MSSQL_SA_PASSWORD='TU_CLAVE_SQL'
```

En Windows, guárdalo con codificación UTF-8.

Cambia `TU_CLAVE_SQL` por una contraseña de al menos 8 caracteres, con mayúsculas, minúsculas y números. Para evitar problemas con la terminal y la cadena de conexión, usa solo letras, números, `-` y `_`.

### 3. Configurar los secretos de la API

Cambia los valores en mayúsculas antes de ejecutar los comandos:

```bash
dotnet user-secrets set "ApiSetting:SecretKey" "TU_CLAVE_JWT" --project ApiEcommerce
dotnet user-secrets set "ConnectionStrings:ConexionSql" "Server=localhost;Database=ApiEcommerceNET8;User ID=SA;Password=TU_CLAVE_SQL;TrustServerCertificate=true;MultipleActiveResultSets=true" --project ApiEcommerce
dotnet user-secrets set "SeedUsers:AdminPassword" "TU_CLAVE_ADMIN" --project ApiEcommerce
dotnet user-secrets set "SeedUsers:UserPassword" "TU_CLAVE_USUARIO" --project ApiEcommerce
```

- `TU_CLAVE_JWT`: texto aleatorio de al menos 32 caracteres.
- `TU_CLAVE_SQL`: la misma contraseña del archivo `.env`.
- `TU_CLAVE_ADMIN` y `TU_CLAVE_USUARIO`: contraseñas de los dos usuarios iniciales.

Usa también solo letras, números, `-` y `_` en estos valores.

### 4. Iniciar SQL Server

```bash
docker compose -f ApiEcommerce/docker-compose.yaml up -d
```

Espera unos 30 segundos a que SQL Server termine de iniciar.

### 5. Crear la base de datos

```bash
dotnet ef database update --project ApiEcommerce
```

Este comando aplica las migraciones y carga los datos iniciales: roles, usuarios, categorías y productos. Si no puede conectarse, espera unos segundos y vuelve a ejecutarlo.

### 6. Ejecutar la API

```bash
dotnet run --project ApiEcommerce --launch-profile http
```

Abre Swagger en <http://localhost:5140/swagger>. Puedes cambiar entre las versiones `v1` y `v2` en la parte superior.

## Cómo probarla

| Usuario | Rol | Contraseña |
|---|---|---|
| `admin@admin.com` | Admin | La de `SeedUsers:AdminPassword` |
| `user@user.com` | User | La de `SeedUsers:UserPassword` |

1. En Swagger, ejecuta `POST /api/v1/User/Login`. Si Swagger pide `version`, escribe `1`. Envía:

   ```json
   {
     "userName": "admin@admin.com",
     "password": "TU_CLAVE_ADMIN"
   }
   ```

2. Copia el `token` de la respuesta. Caduca a las 2 horas.
3. Pulsa **Authorize** y pega el token, sin escribir `Bearer` delante.
4. Prueba un endpoint protegido, como `GET /api/v1/User`.

### Endpoints principales

| Recurso | Ruta | Acceso |
|---|---|---|
| Categorías v1 | `/api/v1/Categories` | Consultar: público. Crear, editar y eliminar: Admin |
| Categorías v2 | `/api/v2/Categories` | Consultar: público. Crear, editar y eliminar: Admin |
| Productos | `/api/v1/Products` | Listado, detalle y paginación (`/Paged`): público. Lo demás: Admin |
| Usuarios | `/api/v1/User` | Registro y login: público. Consultar usuarios: Admin |

## Detener el entorno

Detén la API con `Ctrl+C` y luego SQL Server con:

```bash
docker compose -f ApiEcommerce/docker-compose.yaml down
```

Los datos se conservan en un volumen de Docker. Las contraseñas de SQL Server y de los usuarios iniciales se aplican al crear la base de datos, así que cambiarlas después en la configuración no modifica las existentes.

### Empezar de cero

Si olvidas o quieres cambiar esas contraseñas, puedes crear la base de datos de nuevo. **Este comando borra todos los datos:**

```bash
docker compose -f ApiEcommerce/docker-compose.yaml down -v
```

Después, actualiza las contraseñas y repite los pasos 4 a 6. La contraseña de SQL Server debe ser la misma en `ApiEcommerce/.env` y en `ConnectionStrings:ConexionSql`.
