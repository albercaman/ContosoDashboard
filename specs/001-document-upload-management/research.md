# Investigación y decisiones

## Decisión: arquitectura local existente

- **Decisión**: ampliar ContosoDashboard con un servicio de documentos, EF Core para metadatos y almacenamiento local para el contenido.
- **Motivo**: reutiliza autenticación, `User`, DI y la separación de responsabilidades existentes, y respeta la Constitución de operación local.
- **Alternativas consideradas**: crear API, SPA o servicio independiente; descartadas por duplicar autenticación y añadir complejidad ajena al MVP.

## Decisión: un único documento personal por carga

- **Decisión**: cada operación de carga acepta exactamente un archivo y lo asocia al usuario autenticado; título y categoría son obligatorios, y la descripción es opcional.
- **Motivo**: coincide con el alcance aprobado y evita resultados parciales o asociaciones de equipo/proyecto.
- **Alternativas consideradas**: cargas por lotes, tareas/proyectos, propiedad administrativa o compartición; expresamente excluidas.

## Decisión: límite y validación del formato

- **Decisión**: tratar el límite como 25 MiB (26.214.400 bytes), inclusive. Mantener una lista cerrada de extensiones permitidas: `.pdf`, `.doc`, `.docx`, `.xls`, `.xlsx`, `.ppt`, `.pptx`, `.txt`, `.jpg`, `.jpeg` y `.png`. En servidor, validar extensión y formato real del contenido; no confiar en el nombre, la extensión ni el `Content-Type` remitidos por el cliente. Rechazar la extensión/contenido discrepantes o no reconocibles.
- **Motivo**: el límite queda inequívoco y la extensión por sí sola no prueba el tipo del archivo. El tipo registrado se deriva de la validación del servidor.
- **Alternativas consideradas**: confiar en MIME del navegador o permitir cualquier formato; descartadas por no satisfacer la validación de contenido y la lista admitida.
- **Nota de alcance**: la validación de formato no es análisis antivirus. El MVP no escanea malware, no certifica seguridad y es solo para formación.

## Decisión: almacenamiento local no público

- **Decisión**: guardar archivos bajo una ruta local configurable fuera de `wwwroot`, usando un nombre generado no predecible y metadatos separados. Crear el archivo y el registro de forma que los fallos no dejen un documento parcialmente disponible; la eliminación debe poder revertir su etapa inicial si falla antes de confirmar.
- **Motivo**: evita sobrescrituras por nombres repetidos y elude la entrega pública directa de archivos sin autorización.
- **Alternativas consideradas**: nombre de usuario como ruta, carpeta pública estática, nube o BLOB SQL; descartadas por colisiones, acceso sin control o alcance no local.

## Decisión: autorización de propietario en servidor

- **Decisión**: obtener el identificador del propietario desde la identidad autenticada, filtrar la lista en base de datos por ese identificador y volver a comprobar propiedad para cada descarga y eliminación. Denegar o responder de forma indistinguible de «no encontrado» ante identificadores ajenos.
- **Motivo**: ocultar un botón no protege frente a solicitudes directas y el requisito exige impedir acceso cruzado.
- **Alternativas consideradas**: autorizar por rol avanzado, confiar en el ID de la solicitud o filtrar solo en la UI; descartadas.

## Decisión: persistencia mínima y pruebas

- **Decisión**: una entidad `Document` relacionada con el `User` existente, sin etiquetas, comparticiones, actividades ni entidades de equipo. Añadir un proyecto de pruebas mínimo con casos de validación de tamaño/tipo y denegación de descarga/eliminación para otro usuario, además de éxito para el propietario.
- **Motivo**: satisface los requisitos funcionales y el principio de pruebas de seguridad de la Constitución, sin convertir el MVP en una suite extensa.
- **Alternativas consideradas**: pruebas manuales únicamente o una matriz extensa de roles y características; descartadas por insuficientes para acceso entre usuarios o desproporcionadas.

## Decisión: EF Core alineado con .NET 11

- **Decisión**: alinear `Microsoft.EntityFrameworkCore.SqlServer` y `Microsoft.EntityFrameworkCore.Tools` con EF Core 11.0.1, última versión estable consultada, para el destino `net11.0`.
- **Motivo**: la matriz de plataformas de Microsoft asocia EF Core 11 con .NET 11 y marca EF Core 8 como EOL y asociado a .NET 8. La versión 11.0.1 de ambos paquetes se confirmó en NuGet. Tras el cambio, `dotnet restore` y `dotnet build --no-restore` finalizaron correctamente con cero errores; las pruebas del feature y el uso de LocalDB aún deben verificarse.
- **Alternativas consideradas**: mantener EF Core 8, descartado por estar fuera de soporte y no estar asociado oficialmente con .NET 11; cambiar el target del proyecto, descartado porque la decisión del usuario es mantener .NET 11.
- **Fuentes**:
  - Microsoft, [Versiones de .NET compatibles con EF Core](https://learn.microsoft.com/en-us/ef/core/miscellaneous/platforms): tabla de compatibilidad por versión; EF Core 8 está marcado EOL y asociado a .NET 8.
  - NuGet: las últimas versiones estables consultadas de `Microsoft.EntityFrameworkCore.SqlServer` y `Microsoft.EntityFrameworkCore.Tools` son 11.0.1.
