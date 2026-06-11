# SchoolApi.RepositoryService

API sencilla en ASP.NET Core / .NET 10 con EF Core, SQL Server, database-first, DTOs, mappers manuales, repositories y services.

## Arquitectura

```txt
Controllers  ->  Services  ->  Repositories  ->  SchoolContext / EF Core  ->  SQL Server SchoolDB
                DTOs + validaciones       Entidades EF
```

Los controllers solo inyectan services. Los services inyectan repositories y hacen validaciones + mapeo. Los repositories inyectan `SchoolContext` y ejecutan consultas EF Core.


## Solución

El proyecto ahora incluye una solución de Visual Studio / .NET CLI:

```txt
SchoolApi.RepositoryService.sln
```

Puedes abrir esa solución directamente desde Visual Studio, Rider o VS Code, o compilarla con:

```bash
dotnet restore SchoolApi.RepositoryService.sln
dotnet build SchoolApi.RepositoryService.sln
```

## Requisitos

- .NET 10 SDK
- SQL Server / LocalDB
- EF Core CLI:

```bash
dotnet tool install --global dotnet-ef --version 10.*
# o
dotnet tool update --global dotnet-ef --version 10.*
```

## Configurar conexión

Para desarrollo local con LocalDB:

```bash
dotnet user-secrets init

dotnet user-secrets set "ConnectionStrings:SchoolDb" "Server=(localdb)\MSSQLLocalDB;Database=SchoolDB;Trusted_Connection=True;TrustServerCertificate=True;"
```

También hay una connection string local sin password en `appsettings.json`.

## Database-first / scaffolding

Si ya tienes creada la base `SchoolDB`, puedes regenerar el contexto y las entidades con:

### Windows PowerShell

```powershell
./scripts/scaffold-db-first.ps1
```

### Bash/macOS/Linux

```bash
./scripts/scaffold-db-first.sh
```

Comando equivalente:

```bash
dotnet ef dbcontext scaffold "Name=ConnectionStrings:SchoolDb" Microsoft.EntityFrameworkCore.SqlServer \
  --context SchoolContext \
  --context-dir Data \
  --output-dir Models \
  --no-onconfiguring \
  --force
```

Importante: no uses `--use-database-names`, porque los controllers/services/repositories esperan propiedades en PascalCase como `CourseId`, `DepartmentId`, `PersonId`, etc.


## Abrir la solución

El proyecto ya viene agregado a la solución:

```txt
SchoolApi.RepositoryService.sln
```

Puedes abrir ese archivo desde Visual Studio, Rider o VS Code. Desde terminal también puedes ejecutar los comandos `dotnet restore`, `dotnet build` y `dotnet run` dentro de la carpeta raíz.

## Ejecutar

```bash
dotnet restore
dotnet build
dotnet run
```

En desarrollo, el documento OpenAPI queda en:

```txt
/openapi/v1.json
```

## Endpoints incluidos

```txt
GET     /api/students
GET     /api/students/{id}
POST    /api/students
PUT     /api/students/{id}
DELETE  /api/students/{id}

GET     /api/departments
GET     /api/departments/{id}
POST    /api/departments
PUT     /api/departments/{id}
DELETE  /api/departments/{id}

GET     /api/courses
GET     /api/courses/{id}
POST    /api/courses
PUT     /api/courses/{id}
DELETE  /api/courses/{id}

GET     /api/student-grades
GET     /api/student-grades/{id}
POST    /api/student-grades
PUT     /api/student-grades/{id}
DELETE  /api/student-grades/{id}
```

## Ejemplos de JSON

Crear estudiante:

```json
{
  "firstName": "Laura",
  "lastName": "Gomez",
  "enrollmentDate": "2026-06-04T00:00:00"
}
```

Crear departamento:

```json
{
  "departmentId": 99,
  "name": "Software Engineering",
  "budget": 250000,
  "startDate": "2026-06-04T00:00:00",
  "administrator": null
}
```

Crear curso:

```json
{
  "courseId": 9001,
  "title": "Intro to APIs",
  "credits": 3,
  "departmentId": 99
}
```

Crear calificación:

```json
{
  "studentId": 1,
  "courseId": 9001,
  "grade": 3.75
}
```

## Nota sobre la base SchoolDB

La base School de Microsoft guarda estudiantes e instructores en la tabla `Person`. Por eso el endpoint `/api/students` filtra por:

```csharp
person.Discriminator == "Student"
```

Si regeneras el modelo con scaffolding, deja intactas las carpetas `Controllers`, `Services`, `Repositories`, `Dtos`, `Mappers` y `Common`.
