# Software Engineering Labs

Laboratorio práctico de ASP.NET Core, Node.js con TypeScript y Angular. Cada ejercicio plantea un problema, un contrato compartido y criterios para verificar tu implementación.

| Carpeta | Uso |
| --- | --- |
| [`apps/api-dotnet`](apps/api-dotnet) | API en C# con ASP.NET Core |
| [`apps/api-node`](apps/api-node) | API en Node.js con TypeScript |
| [`apps/web-angular`](apps/web-angular) | Aplicación en Angular 21 |
| [`exercises`](exercises) | Enunciados y datos de prueba |

## Primer ejercicio

[Importar un millón de cuentas de usuario](exercises/01-importacion-masiva/README.md). Empieza con la API en C# y el CSV de ejemplo. Luego implementa el mismo contrato en Node.js y conecta Angular para consultar el avance.

## PostgreSQL local

Con Docker Desktop en ejecución, abre PowerShell en la raíz del repositorio y ejecuta:

```powershell
Copy-Item .env.example .env
docker compose up -d --wait
docker compose exec postgres psql -U labs -d software_engineering_labs -c "SELECT current_database();"
```

Ambas APIs pueden conectarse desde tu equipo a `127.0.0.1:5432` con la base `software_engineering_labs`, el usuario `labs` y la contraseña local de `.env`. Si el puerto está ocupado, cambia `POSTGRES_PORT` en `.env` y usa ese mismo puerto en las conexiones.

| API | Ejemplo de conexión con la contraseña de desarrollo |
| --- | --- |
| C# con Npgsql | `Host=127.0.0.1;Port=5432;Database=software_engineering_labs;Username=labs;Password=labs-local` |
| Node.js con `pg` | `postgresql://labs:labs-local@127.0.0.1:5432/software_engineering_labs` |

`docker compose down` detiene el servicio y conserva los datos en el volumen `postgres_data`. Docker aplica la contraseña de `.env` al inicializar un volumen vacío. Las tablas se crean como parte del ejercicio.
