# Plan de implementación: carga y administración de documentos personales

**Rama prevista**: `001-document-upload-management` | **Fecha**: 2026-12-31 | **Especificación**: [spec.md](./spec.md)
**Entrada**: alcance aprobado del MVP en `/specs/001-document-upload-management/spec.md`

## Resumen

Permitir que un empleado autenticado cargue un archivo personal cada vez, con título y categoría obligatorios y descripción opcional; validar límite de 25 MiB, extensión y contenido; guardarlo en el sistema de archivos local; y permitir que solo su propietario lo liste, descargue o elimine tras confirmar. La solución reutiliza el usuario y la autenticación existentes, persiste metadatos con EF Core y mantiene los archivos fuera de `wwwroot`. El acceso se comprueba en el servicio para cada operación, no solo en la interfaz o la ruta.

Este MVP es exclusivamente de formación. No incluye análisis de malware ni garantiza que los archivos sean seguros para producción.

## Contexto técnico

**Lenguaje y versión**: C#; aplicación `net11.0` y ASP.NET Core 11
**Dependencias principales**: Blazor Server, Razor Pages, EF Core SqlServer/Tools 11.0.1, SQL Server LocalDB, Bootstrap 5.3
**Almacenamiento**: metadatos en SQL Server LocalDB; contenido en un directorio local configurable, fuera de `wwwroot`
**Pruebas**: proyecto mínimo `tests/ContosoDashboard.Tests`; pruebas enfocadas de validación y autorización de descarga/eliminación
**Plataforma objetivo**: entorno local de formación en Windows
**Tipo de proyecto**: aplicación web Blazor Server/Razor Pages existente
**Objetivo de rendimiento**: aceptar archivos válidos de hasta 25 MiB; al menos el 95 % debe quedar disponible en menos de 30 segundos en formación local, y completar la carga debe requerir menos de 3 minutos para el usuario
**Restricciones**: una sola carga por petición; título y categoría requeridos; extensión y contenido deben coincidir con la lista permitida; almacenamiento local; sin nuevas identidades ni servicios externos
**Escala y alcance**: uso personal en formación; no se añaden asociaciones ni permisos de proyectos, tareas o equipos

### Línea base de EF Core

El proyecto apunta a `net11.0`; `Microsoft.EntityFrameworkCore.SqlServer` y
`Microsoft.EntityFrameworkCore.Tools` se han alineado en la última versión
estable consultada, 11.0.1. La matriz de Microsoft asocia EF Core 11 con .NET
11. La restauración y compilación posteriores finalizaron correctamente, con
cero errores; queda pendiente validar las pruebas del feature y el uso de
LocalDB durante la implementación. La compilación conserva una advertencia
NU1903 de alta gravedad para `Microsoft.Bcl.Cryptography` 10.0.2.

## Comprobación de la Constitución

### Puerta previa al diseño

- **Formación y límites de seguridad**: CUMPLE; se declara que no hay escaneo de malware y no se presenta el MVP como apto para producción.
- **Ejecución local y sin nube**: CUMPLE; LocalDB y sistema de archivos local.
- **Autorización y aislamiento**: CUMPLE en diseño; identidad autenticada como propietario y autorización por objeto en lista, descarga y eliminación, también ante acceso directo por identificador.
- **Separación de responsabilidades**: CUMPLE; interfaz de usuario, servicio, persistencia, validación y almacenamiento tienen límites claros.
- **Pruebas mínimas y deterministas**: CUMPLE; cobertura enfocada de validación y denegación entre usuarios para descarga y eliminación.
- **Línea base tecnológica**: CUMPLE; el proyecto usa `net11.0` y EF Core 11.0.1, alineados según la matriz de plataformas de Microsoft.
- **Complejidad**: CUMPLE; no se añaden entidades de equipo, compartición, auditoría, análisis antivirus, nube ni abstracciones para funciones excluidas.

No quedan aclaraciones funcionales pendientes para este diseño. El límite se fija en 25 MiB (26.214.400 bytes), incluido ese tamaño.

## Estructura del proyecto

### Documentación de la característica

```text
specs/001-document-upload-management/
├── plan.md
├── research.md
├── data-model.md
├── quickstart.md
├── contracts/
│   ├── document-service-contract.md
│   └── http-delivery-contract.md
└── tasks.md
```

### Código previsto (no se modifica en esta planificación)

```text
ContosoDashboard/
├── Models/Document.cs
├── Data/ApplicationDbContext.cs
├── Services/
│   ├── IDocumentService.cs
│   ├── DocumentService.cs
│   ├── IFileStorageService.cs
│   ├── LocalFileStorageService.cs
│   ├── IFileValidator.cs
│   └── FileValidator.cs
└── Pages/
    ├── Documents.razor
    └── rutas autenticadas de carga, descarga y eliminación
tests/
└── ContosoDashboard.Tests/
```

**Decisión de estructura**: ampliar la aplicación web y el modelo `User` existentes. `Document` mantiene una relación de propietario con `User`; no se crean usuarios, roles ni entidades de proyecto/tarea/equipo nuevas. La lógica de autorización reside en el servicio y se vuelve a aplicar en cada acceso directo.

## Alcance del MVP

Incluye: carga individual; título y categoría obligatorios; descripción opcional; máximo de 25 MiB; tipos y extensiones permitidos con validación del contenido; almacenamiento local; lista propia; descarga propia; eliminación propia con confirmación; denegación de acceso cruzado; pruebas enfocadas.

Quedan fuera: proyectos, tareas y equipos; roles avanzados; compartición; búsqueda y filtros; vista previa; dashboard; notificaciones; auditoría e informes; cargas en lote; almacenamiento en nube; análisis de malware. La lista de categorías es solo vocabulario descriptivo y no crea relaciones con proyectos o equipos.

## Complejidad

No se identifican excepciones a la Constitución ni complejidad adicional que requiera justificación.

## Revisión de la Constitución tras el diseño

- **Ejecución local**: CUMPLE; base de datos local y archivos fuera de `wwwroot`.
- **Autorización y aislamiento**: CUMPLE en el contrato; se deben verificar propietario y usuario autenticado en el servidor para listar, descargar y eliminar. Las pruebas deben cubrir propietario y otro usuario.
- **Separación de responsabilidades**: CUMPLE; validación, servicio de documentos, persistencia y almacenamiento local quedan separados.
- **Pruebas y diagnóstico**: CUMPLE; conjunto pequeño y determinista; errores claros sin registrar contenido de archivos, credenciales ni datos personales.
- **Límites de formación**: CUMPLE; la ausencia de análisis de malware está destacada como limitación no apta para producción.
- **Tecnología**: CUMPLE; `net11.0` y EF Core 11.0.1 comparten la versión principal. La compilación, pruebas y acceso a LocalDB deben verificarse durante la implementación.
