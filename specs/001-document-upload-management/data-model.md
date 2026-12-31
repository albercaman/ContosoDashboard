# Modelo de datos

## Documento (`Document`)

Representa un archivo personal disponible para su propietario. El contenido binario se guarda en el sistema de archivos local; SQL Server conserva solo los metadatos y una referencia relativa controlada.

| Campo | Tipo | Reglas |
|---|---|---|
| `DocumentId` | entero, clave | Generado por la base de datos |
| `Title` | cadena (1–255) | Obligatorio; no vacío tras recortar espacios |
| `Description` | cadena (0–2000), nullable | Opcional |
| `Category` | enumeración | Obligatoria; una de las categorías definidas abajo |
| `OwnerUserId` | entero, FK | Obligatorio; referencia a `User.UserId`; asignado desde la identidad autenticada |
| `OriginalFileName` | cadena (1–255) | Nombre de presentación saneado; nunca se usa como ruta |
| `StoredRelativePath` | cadena (1–1024) | Ruta relativa generada por el servidor, dentro de la raíz local configurada |
| `FileExtension` | cadena (1–10) | Extensión normalizada y permitida |
| `ContentType` | cadena (1–255) | Tipo reconocido en el servidor y concordante con extensión/contenido |
| `FileSizeBytes` | entero largo | De 1 a 26.214.400 bytes inclusive (25 MiB) |
| `UploadedAtUtc` | fecha y hora UTC | Asignada en servidor |

### Categorías

Conjunto cerrado: `ProjectDocuments` («Documentos de proyecto»), `TeamResources` («Recursos de equipo»), `PersonalFiles` («Archivos personales»), `Reports` («Informes»), `Presentations` («Presentaciones») y `Other` («Otros»). Son etiquetas de clasificación únicamente; las dos primeras no implican asociación ni acceso a proyectos o equipos.

### Tipos admitidos

| Extensiones | Formato que debe confirmar la validación del servidor |
|---|---|
| `.pdf` | PDF |
| `.doc`, `.docx` | Documento Word correspondiente |
| `.xls`, `.xlsx` | Libro Excel correspondiente |
| `.ppt`, `.pptx` | Presentación PowerPoint correspondiente |
| `.txt` | Texto plano |
| `.jpg`, `.jpeg` | JPEG |
| `.png` | PNG |

El nombre y el `Content-Type` del cliente no se consideran evidencia suficiente. Una extensión no permitida, un contenido no reconocido o una discordancia se rechazan antes de persistir un documento disponible. Esta validación no incluye análisis de malware.

## Empleado (`User`) existente

No se añade una entidad de empleado ni un rol nuevo. `User.UserId` es el propietario persistido; su valor procede de la sesión autenticada y no de un campo editable enviado por el cliente.

## Relaciones e índices

- Cada `Document` pertenece a un único `User`; un usuario puede tener cero o varios documentos.
- Índice por `(OwnerUserId, UploadedAtUtc)` para listar los documentos propios en orden de carga.
- No hay relaciones a proyectos, tareas, equipos, comparticiones, notificaciones o registros de actividad.

## Reglas de acceso y ciclo de vida

- **Creación**: validar tamaño, extensión, contenido y metadatos; escribir con nombre interno generado y publicar los metadatos solo cuando el archivo esté disponible. Si falla la persistencia, retirar el archivo temporal/final creado.
- **Consulta**: la consulta de lista incluye siempre `OwnerUserId == usuario autenticado`; no se aceptan filtros de propietario aportados por el cliente.
- **Descarga**: cargar metadatos con filtro simultáneo por identificador y propietario antes de resolver la ruta local.
- **Eliminación**: solo el propietario autenticado puede iniciar la operación; la UI pide confirmación antes de enviarla. Una cancelación no produce llamada de eliminación. Si falla antes de confirmar, conservar registro y archivo.
- **Colisiones y rutas**: el nombre original nunca determina el destino; validar que la ruta resuelta permanece dentro de la raíz configurada.
- **Exposición**: metadatos de un usuario no se muestran a otro; los identificadores desconocidos y ajenos pueden recibir la misma respuesta externa para no confirmar la existencia.

**Limitación de formación**: no hay antivirus ni escaneo de malware. La validación de formato y la autorización no deben describirse como controles suficientes para producción.
