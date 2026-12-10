# Student Management System

Sistema académico de gestión de estudiantes con inicio de sesión y operaciones CRUD. La interfaz web usa Razor Pages; una API REST y el servicio de aplicación comparten el acceso a Supabase/PostgreSQL.

## Tecnologías

- C# y ASP.NET Core Razor Pages / Web API en .NET 8.
- Supabase con PostgreSQL.
- Pruebas de interfaz en C# con Selenium WebDriver, NUnit y ExtentReports sobre .NET 9.
- Google Chrome y Selenium Manager para ejecutar el navegador.

## Funcionalidades

- Login con cookie de autenticación y cierre de sesión.
- Listado de estudiantes con matrícula, nombre, apellido, correo y carrera.
- Búsqueda parcial, sin distinguir mayúsculas, por nombre o matrícula.
- Registro con validación de campos y rechazo de matrícula duplicada.
- Edición, eliminación y detalle de estudiantes.
- API REST y Swagger en entorno Development.

## Requisitos

- SDK de .NET 8 y SDK de .NET 9.
- Google Chrome.
- Proyecto Supabase activo, con la tabla y permisos indicados abajo.
- Git para clonar el repositorio.

## Configuración local

Desde la raíz del repositorio, configura Supabase y las credenciales del login mediante User Secrets. Los valores son locales y no deben agregarse al repositorio:

```bash
dotnet user-secrets init --project StudentManagementSystem.csproj
dotnet user-secrets set "Supabase:Url" "https://YOUR_PROJECT.supabase.co" --project StudentManagementSystem.csproj
dotnet user-secrets set "Supabase:Key" "YOUR_PUBLISHABLE_KEY" --project StudentManagementSystem.csproj
dotnet user-secrets set "Authentication:Username" "YOUR_TEST_USERNAME" --project StudentManagementSystem.csproj
dotnet user-secrets set "Authentication:Password" "YOUR_TEST_PASSWORD" --project StudentManagementSystem.csproj
```

La aplicación necesita una tabla `public.students` con estas columnas:

| Columna | Tipo | Restricciones |
|---|---|---|
| `id` | `BIGINT` | Clave primaria, identity |
| `first_name` | `TEXT` | Obligatoria |
| `last_name` | `TEXT` | Obligatoria |
| `enrollment_number` | `TEXT` | Obligatoria, única |
| `email` | `TEXT` | Obligatorio, único |
| `career` | `TEXT` | Obligatoria |

Las políticas RLS y los permisos de Supabase deben permitir las operaciones que usa la aplicación académica.

## Levantar la aplicación

Desde la raíz del repositorio:

```bash
dotnet restore StudentManagementSystem.csproj
dotnet run --project StudentManagementSystem.csproj --launch-profile http
```

El perfil `http` usa `http://localhost:5108` y configura Development, que es donde ASP.NET Core carga User Secrets. También existe el perfil `https` en `Properties/launchSettings.json`.

## Usuario de prueba

No hay un usuario ni contraseña de prueba hardcodeados. El usuario de pruebas es el configurado localmente en `Authentication:Username` y `Authentication:Password` mediante User Secrets. Para Selenium se pueden sobrescribir con las variables `TEST_USERNAME` y `TEST_PASSWORD`.

## Ejecutar las pruebas Selenium

1. Deja la aplicación ejecutándose en una terminal, como se indica arriba.
2. En otra terminal, ejecuta:

```powershell
$env:BASE_URL = "http://localhost:5108"
dotnet test StudentManagementSystem.Tests/StudentManagementSystem.Tests.csproj
```

La suite abre Chrome. `HEADLESS=true` permite ejecutarlo sin ventana. Las pruebas de CRUD preparan sus propios registros con valores únicos y los eliminan al terminar. No ejecutes varias copias simultáneamente contra la misma base de datos.

La suite incluye **21 casos** para SS-1 a SS-5 y SS-8 a SS-12, además de validaciones de login vacío, correo inválido, matrícula duplicada y búsqueda sin resultados. Cada caso lleva un ID `TC-SS-*` y usa esperas explícitas.

## Evidencia y casos

- Capturas por ejecución: `evidence/screenshots/{Fixture}/`.
- Reporte HTML ExtentReports: `evidence/report/TestReport.html`.
- Matriz de casos con precondiciones, pasos y resultados: [docs/casos-de-prueba.md](docs/casos-de-prueba.md).

Las pruebas guardan una captura al terminar cada caso, incluso si falla. El reporte refleja la última ejecución de NUnit.

## Estructura

```text
Controllers/                     API REST
Data/                            Contexto de datos existente
Models/                          Modelo Student y validaciones
Pages/                           Login, listado, registro y detalle Razor
Services/                        Contrato y acceso a Supabase
StudentManagementSystem.Tests/
  Base/                          Setup/teardown Selenium
  Config/                        URL y credenciales de prueba
  Helpers/                       Capturas y reporte ExtentReports
  Pages/                          Page Objects Selenium
  Tests/                          Casos NUnit por historias
docs/                            Documentación de pruebas
evidence/report/                 Reporte HTML
evidence/screenshots/             Capturas Selenium
```

## API

La API de estudiantes usa `/api/students`:

| Método | Ruta | Acción |
|---|---|---|
| `GET` | `/api/students` | Listar estudiantes |
| `GET` | `/api/students/{id}` | Consultar por ID |
| `POST` | `/api/students` | Crear estudiante |
| `PUT` | `/api/students/{id}` | Actualizar estudiante |
| `DELETE` | `/api/students/{id}` | Eliminar estudiante |

En Development, Swagger está disponible en `/swagger`.

## Seguridad

Esta aplicación es para demostración académica. No uses una clave `service_role` en el cliente Supabase y no publiques User Secrets ni datos personales. Configura RLS y permisos adecuados para el entorno donde se ejecute.


## Pruebas automatizadas

Las pruebas de interfaz usan **C#**, **NUnit** y **Selenium WebDriver** (ChromeDriver/Selenium Manager), además de ExtentReports. El proyecto principal usa .NET 8 y el proyecto de pruebas .NET 9. Requieren los SDK correspondientes, Google Chrome, una configuración de Supabase válida y credenciales de login configuradas en User Secrets o variables de entorno.

Desde la raíz, inicia la aplicación con:

```bash
dotnet run --project StudentManagementSystem.csproj --launch-profile https
```

En otra terminal, ejecuta las pruebas:

```bash
dotnet test StudentManagementSystem.Tests/StudentManagementSystem.Tests.csproj
```

Por defecto las pruebas usan `https://localhost:7214`; puedes cambiarlo con `BASE_URL`. Las credenciales se leen de los User Secrets de la app (`Authentication:Username`, `Authentication:Password`) o se sustituyen con `TEST_USERNAME` y `TEST_PASSWORD`; `HEADLESS=true` activa Chrome headless y `SLOW_MO_MS=700` agrega pausas entre interacciones para observar el navegador. Configura también `Supabase:Url` y `Supabase:Key` para la app. No añadas secretos al repositorio.

El reporte HTML queda en `StudentManagementSystem.Tests/Reports/TestReport.html` y las capturas por caso en `StudentManagementSystem.Tests/Screenshots/{Fixture}/`. Ambas ubicaciones se conservan en Git como evidencia.

| Historia | Pruebas incluidas |
|---|---|
| SS-1 | Login válido y validación de campos vacíos |
| SS-2 | Credenciales inválidas y campos vacíos |
| SS-3 | Alta válida, nombre obligatorio y límites del modelo |
| SS-4 | Edición válida, correo inválido y carrera de longitud máxima |
| SS-5 | Eliminación válida, ID inexistente y registro recién creado |

