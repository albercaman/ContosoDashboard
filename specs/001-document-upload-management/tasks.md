# Tareas: MVP de documentos personales

**Entrada**: diseño en `/specs/001-document-upload-management/`
**Prerrequisitos**: `plan.md`, `spec.md`, `research.md`, `data-model.md` y `contracts/`

Las tareas cubren exclusivamente el MVP aprobado. Los identificadores de historia apuntan a las historias de `spec.md`: carga (US1), lista/descarga propios (US2) y eliminación confirmada (US3).

## Fase 1: línea base

- [x] T001 Confirmar que el cambio se limita a carga individual, lista/descarga/eliminación propias y validación, siguiendo `specs/001-document-upload-management/plan.md`.
- [x] T002 Confirmar que `ContosoDashboard/ContosoDashboard.csproj` usa EF Core 11.0.1 con `net11.0` y que la matriz de plataformas oficial asocia esas versiones.
- [x] T003 Restaurar y compilar `ContosoDashboard/ContosoDashboard.csproj` con .NET 11; la restauración y compilación finalizaron con cero errores. Tras actualizar `Microsoft.Bcl.Cryptography`, no quedan paquetes vulnerables según la auditoría; persisten advertencias de análisis de código.
- [x] T004 Definir la ruta local configurable fuera de `ContosoDashboard/wwwroot` y cómo se crea/actualiza el esquema de metadatos para la base de formación existente, sin borrar datos del usuario de manera implícita.

## Fase 2: persistencia y servicios

- [x] T005 [P] Añadir `Document` y su relación/índice de propietario en `ContosoDashboard/Models/Document.cs` y `ContosoDashboard/Data/ApplicationDbContext.cs`, siguiendo `data-model.md`.
- [x] T006 [P] Implementar el validador de límite, extensiones y contenido en `ContosoDashboard/Services/IFileValidator.cs` y `ContosoDashboard/Services/FileValidator.cs`; derivar el tipo en servidor y rechazar discrepancias.
- [x] T007 Implementar almacenamiento local con nombres generados, protección frente a traversal y rollback en `ContosoDashboard/Services/IFileStorageService.cs` y `ContosoDashboard/Services/LocalFileStorageService.cs`.
- [x] T008 Implementar `IDocumentService` y `DocumentService` para carga individual y lista propia en `ContosoDashboard/Services/IDocumentService.cs` y `ContosoDashboard/Services/DocumentService.cs`.
- [x] T009 Implementar descarga y eliminación con comprobación de propiedad por objeto en cada operación dentro de `ContosoDashboard/Services/DocumentService.cs`; no aceptar el ID del propietario del cliente.
- [x] T010 Registrar los servicios y opciones locales en `ContosoDashboard/Program.cs` sin añadir nube, analizador de malware, roles ni notificaciones.

## Fase 3: interfaz y rutas

- [x] T011 [US1] Añadir la interfaz autenticada de carga individual con título/categoría obligatorios, descripción opcional y errores claros en `ContosoDashboard/Pages/Documents.razor`.
- [x] T012 [US2] Añadir la lista de documentos propios y acción de descarga, mostrando solo los metadatos permitidos en `ContosoDashboard/Pages/Documents.razor`.
- [x] T013 [US2] Añadir la ruta de descarga autenticada `GET /documents/{documentId}/download` con comprobación de propietario y cabeceras seguras en la aplicación.
- [x] T014 [US3] Añadir confirmación de eliminación en la UI y ruta autenticada `DELETE /documents/{documentId}`; cancelar no debe llamar al servicio y los intentos ajenos deben denegarse.

## Fase 4: pruebas y validación

- [x] T015 [P] Añadir pruebas enfocadas de límite, extensión permitida/no permitida y discordancia entre extensión y contenido en `tests/ContosoDashboard.Tests/`.
- [x] T016 Añadir pruebas deterministas de propietario frente a otro usuario para descarga y eliminación en `tests/ContosoDashboard.Tests/`; cubrir éxito del propietario y denegación del otro usuario.
- [x] T017 Ejecutar `dotnet test tests/ContosoDashboard.Tests/ContosoDashboard.Tests.csproj` y `dotnet build ContosoDashboard/ContosoDashboard.csproj`; compilación sin errores (11 advertencias preexistentes), 9 pruebas superadas y auditoría sin paquetes vulnerables.
- [x] T018 Validar los escenarios de `specs/001-document-upload-management/quickstart.md`, incluidos cancelación/confirmación y acceso directo cruzado; revisar que no se registre contenido, credenciales o datos personales.

## Dependencias

- T003 y T004 preparan el entorno; T005–T010 preparan el servicio; T011–T014 dependen del servicio y sus contratos.
- T015 puede avanzar con el validador; T016 depende de las operaciones de descarga/eliminación; T017–T018 dependen de la implementación.
- No hay tareas de proyectos/tareas/equipos, compartición, búsqueda, vista previa, dashboard, notificaciones, auditoría/informes, lotes, nube ni escaneo de malware.
