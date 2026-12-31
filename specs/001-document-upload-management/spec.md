# Feature Specification: Gestión de carga y administración de documentos

**Feature Branch**: `001-document-upload-management`
**Created**: 2026-12-30  
**Status**: Draft  
**Input**: Actualización aprobada del alcance MVP para la carga y administración de documentos

## User Scenarios & Testing *(mandatory)*

### User Story 1 - Cargar un documento personal (Priority: P1)

Un empleado autenticado selecciona un único documento propio, introduce su título, una categoría y opcionalmente una descripción, y lo carga en el sistema. Después, recibe un resultado claro que indica si la carga se ha aceptado o rechazado.

**Why this priority**: La carga validada es el punto de entrada principal del MVP y permite conservar documentos personales en un entorno de formación local.

**Independent Test**: Cargar un documento válido con metadatos completos y validar que queda disponible solo para su propietario; intentar archivos mayores de 25 MB y tipos no permitidos y comprobar su rechazo.

**Acceptance Scenarios**:

1. **Given** un empleado autenticado que selecciona un único archivo permitido de 25 MB o menos, **When** proporciona un título y una categoría y confirma la carga, **Then** el documento se guarda en el almacenamiento local y queda asociado a su cuenta personal con descripción opcional, categoría, fecha de carga, tamaño y tipo.
2. **Given** un empleado autenticado selecciona un archivo que supera 25 MB, **When** confirma la carga, **Then** el sistema rechaza el archivo, explica el límite y no crea un documento disponible.
3. **Given** un empleado autenticado selecciona un tipo de archivo no permitido, **When** confirma la carga, **Then** el sistema rechaza el archivo, informa de los tipos permitidos y no crea un documento disponible.
4. **Given** un empleado autenticado introduce un título vacío o no selecciona una categoría, **When** confirma la carga, **Then** el sistema solicita los datos obligatorios y no crea el documento.
5. **Given** un empleado selecciona varios archivos a la vez, **When** inicia la carga, **Then** el sistema informa que el MVP admite una carga de un único archivo y no procesa el conjunto.

---

### User Story 2 - Consultar y descargar documentos propios (Priority: P1)

Un empleado autenticado consulta únicamente sus propios documentos y puede descargar un documento del que es propietario.

**Why this priority**: Permitir acceso restringido a los documentos personales aporta valor práctico sin ampliar el alcance a proyectos, equipos ni compartición.

**Independent Test**: Crear documentos para dos empleados; comprobar que cada usuario solo ve y puede descargar sus documentos y que las solicitudes directas sobre documentos ajenos son denegadas.

**Acceptance Scenarios**:

1. **Given** un empleado autenticado tiene documentos propios, **When** abre la sección de documentos personales, **Then** ve una lista con título, descripción si existe, categoría, fecha de carga, tamaño y tipo.
2. **Given** existen documentos de varios empleados, **When** un empleado abre la lista, **Then** solo aparecen los documentos cuyo propietario es ese empleado.
3. **Given** un empleado propietario solicita la descarga de uno de sus documentos, **When** el documento existe y pertenece a su cuenta, **Then** el sistema entrega el archivo.
4. **Given** un empleado intenta descargar el documento de otro usuario mediante identificación directa o navegación de la interfaz, **When** se procesa la solicitud, **Then** el sistema deniega el acceso y no revela el contenido ni los metadatos del documento ajeno.

---

### User Story 3 - Confirmar y eliminar un documento propio (Priority: P2)

Un empleado propietario puede iniciar la eliminación de uno de sus documentos y debe confirmar la acción antes de que el documento deje de estar disponible.

**Why this priority**: La eliminación reversible hasta confirmación evita borrados accidentales y completa el ciclo básico de administración personal.

**Independent Test**: Como propietario, cancelar y confirmar una eliminación; comprobar que el documento desaparece solo tras la confirmación. Como otro usuario, intentar eliminar el documento ajeno y comprobar la denegación.

**Acceptance Scenarios**:

1. **Given** un empleado propietario solicita eliminar uno de sus documentos, **When** cancela la confirmación, **Then** el documento y su archivo permanecen sin cambios.
2. **Given** un empleado propietario solicita eliminar uno de sus documentos, **When** confirma la eliminación, **Then** el documento y su archivo dejan de estar disponibles y ya no aparecen en su lista.
3. **Given** un empleado intenta eliminar el documento de otro usuario, **When** solicita la acción, **Then** el sistema deniega la operación y conserva el documento ajeno.

---

### Edge Cases

- Un archivo tiene exactamente 25 MB y debe aceptarse si también cumple el tipo permitido.
- Un archivo tiene más de 25 MB y debe rechazarse antes de quedar disponible.
- Un archivo tiene una extensión permitida pero su tipo real no coincide con el tipo permitido; debe rechazarse.
- Un empleado selecciona varios archivos a la vez; no debe producirse una carga parcial ni confusa.
- Un empleado intenta acceder a un documento ajeno por URL, identificador o cualquier acción directa.
- El propietario cancela la confirmación de eliminación o el proceso de eliminación falla; el documento debe permanecer disponible.
- El archivo existe en la lista pero ya no está disponible en el almacenamiento local; el sistema debe mostrar un resultado de error claro sin revelar documentos ajenos.
- Nombres de archivo duplicados entre documentos personales no deben sobrescribir ni mezclar el contenido almacenado.

## Requirements *(mandatory)*

### Functional Requirements

- **FR-001**: El sistema MUST permitir que un empleado autenticado cargue un único archivo a la vez a sus documentos personales.
- **FR-002**: El sistema MUST requerir un título y una categoría para cada carga; la descripción MUST ser opcional.
- **FR-003**: El sistema MUST registrar y mostrar la fecha de carga, el tamaño y el tipo de cada archivo.
- **FR-004**: El sistema MUST rechazar archivos mayores de 25 MB y archivos cuyo tipo no esté permitido.
- **FR-005**: El sistema MUST aceptar únicamente los tipos de archivo definidos para el MVP: PDF, Word (`.doc`, `.docx`), Excel (`.xls`, `.xlsx`), PowerPoint (`.ppt`, `.pptx`), texto plano (`.txt`), JPEG (`.jpg`, `.jpeg`) y PNG (`.png`).
- **FR-006**: El sistema MUST validar tanto la extensión como el tipo de archivo antes de aceptar la carga.
- **FR-007**: El sistema MUST almacenar los archivos admitidos en el sistema de archivos local del entorno de formación.
- **FR-008**: El sistema MUST conservar la autenticación existente y tratar el usuario autenticado como propietario de los documentos que carga.
- **FR-009**: El sistema MUST aplicar autorización a nivel de objeto en la lista, descarga y eliminación.
- **FR-010**: El sistema MUST listar únicamente los documentos cuyo propietario sea el empleado autenticado.
- **FR-011**: El sistema MUST permitir al propietario descargar sus propios documentos.
- **FR-012**: El sistema MUST denegar la descarga y la eliminación de documentos que pertenezcan a otro empleado sin revelar contenido ni metadatos ajenos.
- **FR-013**: El sistema MUST requerir una confirmación explícita antes de eliminar un documento.
- **FR-014**: Tras cancelar o fallar una eliminación, el sistema MUST mantener el documento sin cambios y mostrar un resultado claro.
- **FR-015**: El sistema MUST mostrar una explicación clara cuando el archivo sea demasiado grande, tenga un tipo no permitido o no pase la validación.
- **FR-016**: El sistema MUST contener, como parte de la verificación mínima, pruebas automatizadas enfocadas de validación de archivos y denegación entre usuarios para descarga y eliminación.

*Supuestos*:

- Las categorías disponibles se heredan del vocabulario básico del sistema de documentos y pueden incluir Documentos de proyecto, Recursos de equipo, Archivos personales, Informes, Presentaciones y Otros; en este MVP no se asocia ningún documento a proyectos o equipos.
- La denominación exacta de categorías no modifica el modelo básico; deben existir opciones predefinidas y una opción «Otros».
- El sistema utiliza las identidades y la autenticación existentes de ContosoDashboard, sin proveedores externos ni cuentas nuevas.
- Los archivos válidos se identifican por una combinación de extensión y tipo admitidos; no se realizan análisis antivirus ni escaneo de malware.
- Los fallos de almacenamiento o del proceso de eliminación deben responder de forma visible y segura sin dejar cargas parcialmente disponibles.

*Límites explícitos excluidos del MVP*:

- Asociación a proyectos o tareas.
- Gestión de equipos.
- Roles avanzados o acceso administrativo global.
- Compartición de documentos.
- Búsqueda, filtrado avanzado, ordenación avanzada o vista previa en navegador.
- Integraciones con dashboard, novedades o notificaciones.
- Registros de auditoría y informes.
- Cargas en lote, cargas mixtas o resultados parciales por archivo.
- Almacenamiento en nube.
- Escaneo de malware o antivirus.

### Key Entities *(include if feature involves data)*

- **Documento**: Archivo personal con título, descripción opcional, categoría, fecha de carga, tamaño, tipo y propietario.
- **Empleado**: Usuario autenticado existente que puede cargar, listar, descargar y eliminar únicamente sus documentos propios.

## Success Criteria *(mandatory)*

### Measurable Outcomes

- **SC-001**: El 100 % de los archivos superiores a 25 MB son rechazados antes de crear un documento disponible.
- **SC-002**: El 100 % de los tipos de archivo fuera de la lista permitida son rechazados antes de crear un documento disponible.
- **SC-003**: Un empleado puede completar la carga de un archivo válido con título y categoría en menos de 3 minutos.
- **SC-004**: Al menos el 95 % de las cargas válidas quedan disponibles en menos de 30 segundos en el entorno local de formación.
- **SC-005**: La lista personal nunca muestra documentos de otros propietarios en pruebas representativas con dos o más empleados.
- **SC-006**: El 100 % de los intentos directos de descarga o eliminación por un usuario distinto del propietario son denegados.
- **SC-007**: Una eliminación cancelada conserva el 100 % del archivo y sus metadatos sin cambios.
- **SC-008**: El conjunto mínimo automatizado pasa y cubre explícitamente validación de tamaño/tipo y denegación entre usuarios para descarga y eliminación.

---

**Limitación de formación**: Esta especificación describe un MVP de entrenamiento. Los archivos cargados NO pasan por escaneo de malware ni garantías antivirus y no deben presentarse como seguros para uso de producción.
