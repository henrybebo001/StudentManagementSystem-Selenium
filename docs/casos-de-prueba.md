# Casos de prueba de aceptación

Ejecución final: `dotnet test StudentManagementSystem.Tests/StudentManagementSystem.Tests.csproj --no-restore`, con la aplicación activa y Supabase disponible. Resultado observado: **21 aprobados, 0 fallidos, 0 omitidos**. Las capturas y el reporte de esta ejecución están en `evidence/`.

| ID caso | Historia Jira | Descripción | Precondiciones | Pasos | Datos de prueba | Resultado esperado | Resultado obtenido | Estado |
|---|---|---|---|---|---|---|---|---|
| TC-SS-01 | SS-1 | Login válido; campos visibles y contraseña oculta | App, Supabase y credenciales locales configuradas | Abrir login; verificar campos y tipo password; ingresar credenciales | Usuario válido local | Abre dashboard y no revela contraseña | Dashboard abierto; campos visibles y password enmascarado | Pasó |
| TC-SS-02 | SS-2 | Credenciales incorrectas y reintento | App activa | Ingresar usuario válido y contraseña incorrecta | Contraseña aleatoria inválida | Muestra error, conserva usuario y permite reintentar | Error visible; campos disponibles y usuario conservado | Pasó |
| TC-SS-02-EMPTY-01 | SS-2 | Validación de campos vacíos | App activa | Enviar login sin usuario ni contraseña | Ambos campos vacíos | Muestra ambos mensajes obligatorios y conserva el formulario | Ambos mensajes visibles; campos disponibles | Pasó |
| TC-SS-02-EMPTY-02 | SS-2 | Reintentar con campos vacíos | App activa | Enviar login vacío y comprobar ruta y campos | Ambos campos vacíos | Permanece en login y permite reintentar | Permaneció en login con campos visibles | Pasó |
| TC-SS-03 | SS-3 | Registrar estudiante válido | Sesión autenticada; Supabase disponible | Completar formulario y enviar | Datos sintéticos únicos | Se guarda y aparece en la lista | Registro visible; el test lo eliminó al finalizar | Pasó |
| TC-SS-10-01 | SS-10 | Campo obligatorio vacío | Sesión autenticada | Omitir nombre y enviar los demás datos | Nombre vacío; resto válido | No guarda; resalta el campo y conserva los demás valores | Error de nombre resaltado; valores conservados; no se creó registro | Pasó |
| TC-SS-03-BOUNDARY | SS-3 | Valores mínimo y máximo permitidos | Sesión autenticada; Supabase disponible | Registrar estudiante con longitudes límite | Nombres mínimos y carrera de 100 caracteres | Guarda valores aceptados por el modelo | Registro con límites visible; limpiado al finalizar | Pasó |
| TC-SS-04 | SS-4 | Editar estudiante existente | Sesión autenticada; registro propio creado | Abrir editar; cambiar nombre; guardar | Nombre actualizado y matrícula existente | Lista refleja el cambio | Nombre actualizado en lista; registro limpiado | Pasó |
| TC-SS-04-EMAIL | SS-4 | Rechazar correo inválido al editar | Sesión autenticada; registro propio creado | Abrir editar; escribir correo inválido; guardar | `bad-email` | El navegador bloquea el guardado | Campo inválido; registro original conservado y limpiado | Pasó |
| TC-SS-04-BOUNDARY | SS-4 | Editar carrera con longitud máxima | Sesión autenticada; registro propio creado | Cambiar carrera y guardar | Carrera de 100 caracteres | Guarda y muestra el cambio | Cambio visible; registro limpiado | Pasó |
| TC-SS-05 | SS-5 | Eliminar estudiante | Sesión autenticada; registro propio creado | Eliminar y confirmar | Registro sintético único | Desaparece del listado | Registro eliminado | Pasó |
| TC-SS-05-404 | SS-5 | Eliminar ID inexistente | Sesión autenticada | Enviar eliminación con ID inexistente | `long.MaxValue` | El dashboard sigue disponible | Dashboard cargado sin error de cliente | Pasó |
| TC-SS-05-CLEANUP | SS-5 | Limpiar registro creado por el test | Sesión autenticada | Crear; eliminar; verificar ausencia | Registro sintético único | El registro propio desaparece | Registro eliminado y ausencia verificada | Pasó |
| TC-SS-08 | SS-8 | Listar datos y acciones por estudiante | Sesión autenticada; registro propio creado | Abrir lista; consultar matrícula; revisar acciones | Matrícula, nombres, correo y carrera únicos | Datos correctos y acciones de detalle, edición y eliminación visibles | Datos exactos y tres acciones visibles | Pasó |
| TC-SS-09-02 | SS-9 | Búsqueda sin resultados y limpieza del filtro | Sesión autenticada; registro propio creado | Buscar texto inexistente; comprobar mensaje; borrar texto | Cadena aleatoria sin coincidencias | Muestra mensaje sin resultados; al limpiar restaura lista | Mensaje visible; lista restaurada | Pasó |
| TC-SS-09 | SS-9 | Búsqueda parcial, sin distinción de mayúsculas y por matrícula | Sesión autenticada; dos registros propios | Buscar `mAr`; buscar matrícula; limpiar | Nombres María/Marcos y matrículas únicas | Coincidencias parciales; filtro por matrícula; lista completa al limpiar | Dos coincidencias; una por matrícula; lista restaurada | Pasó |
| TC-SS-10-02 | SS-10 | Correo inválido al registrar | Sesión autenticada | Enviar registro con correo inválido | `invalid-email`; resto válido | No guarda; muestra error y conserva valores | Correo resaltado con error; datos conservados | Pasó |
| TC-SS-10-03 | SS-10 | Rechazar matrícula duplicada | Sesión autenticada; primer registro propio creado | Registrar otro estudiante con matrícula ya usada | Matrícula duplicada; correo distinto | Rechaza duplicado y conserva formulario | Error de matrícula duplicada; segundo registro no aparece | Pasó |
| TC-SS-11 | SS-11 | Cerrar sesión, bloquear URL y navegación Atrás | Sesión autenticada; registro propio creado | Ver logout en páginas protegidas; cerrar sesión; entrar directo; volver atrás | Email sintético para comprobar datos privados | Redirige a login; no muestra datos tras URL directa ni Atrás | Login mostrado; email/datos del dashboard ausentes | Pasó |
| TC-SS-12 | SS-12 | Consultar detalle y regresar a lista | Sesión autenticada; registro propio creado | Abrir detalle; comprobar campos; pulsar Volver | Registro sintético único | Muestra todos los datos en solo lectura y vuelve a lista | Campos correctos; regreso al dashboard | Pasó |
| TC-SS-12-404 | SS-12 | Detalle de ID inexistente | Sesión autenticada | Abrir URL de detalle con ID inexistente | `long.MaxValue` | Muestra error controlado y permite volver | Mensaje de estudiante inexistente y enlace Volver visibles | Pasó |

## Evidencia

- Reporte ExtentReports: `evidence/report/TestReport.html`.
- Una captura de la ejecución final por caso: `evidence/screenshots/{Fixture}/`.
- Los casos ejecutan de forma serial y eliminan los registros sintéticos que crean.
