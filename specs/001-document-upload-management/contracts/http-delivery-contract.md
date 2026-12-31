# Contrato de entrega HTTP

Rutas autenticadas de la aplicación para carga, lista, descarga y eliminación de documentos personales. Pueden implementarse como handlers/endpoints integrados en la aplicación existente; este contrato no prescribe una API de terceros. Todas las rutas de documento exigen autenticación y delegan en el servicio con autorización de propietario.

## `GET /documents`

- Devuelve solo los metadatos del usuario autenticado.
- Campos visibles: identificador propio, título, descripción opcional, categoría, fecha de carga, tamaño y tipo.
- No incluye ruta de almacenamiento ni documentos ajenos.

## `POST /documents`

- Cuerpo `multipart/form-data`: exactamente un campo de archivo, `title`, `category` y `description` opcional.
- Límite de archivo: 26.214.400 bytes (25 MiB), inclusive.
- Respuesta satisfactoria: `201 Created` con metadatos del documento propio y referencia de descarga.
- Solicitud de metadatos o formato inválido: `400 Bad Request` con error comprensible.
- No autenticado: `401 Unauthorized` o el flujo de inicio de sesión configurado.
- Más de un archivo o tamaño excedido: rechazo sin resultado parcial ni documento disponible.
- La validación del servidor comprueba extensión y contenido; el `Content-Type` del cliente no es autoritativo.

## `GET /documents/{documentId}/download`

- Revalida en cada solicitud que el documento pertenece al usuario autenticado.
- `200 OK`: archivo propio como adjunto, con `Content-Type` validado, `Content-Length`, `Content-Disposition: attachment`, `X-Content-Type-Options: nosniff` y `Cache-Control: no-store`.
- Identificador ajeno o inexistente: `404 Not Found` indistinguible, sin contenido ni metadatos.
- Archivo local ausente: error seguro sin revelar documentos ajenos ni rutas físicas.
- La respuesta se sirve desde el servicio/almacenamiento controlado; nunca desde una URL estática ni una ruta del cliente.

## `DELETE /documents/{documentId}`

- La UI solicita confirmación explícita antes de enviar la solicitud; cancelar no llama a esta ruta.
- La ruta vuelve a comprobar propiedad, independientemente de lo mostrado en la UI.
- Éxito: `204 No Content`; identificador ajeno o inexistente: `404 Not Found` indistinguible, conservando el documento ajeno.
- Los endpoints basados en cookies deben respetar las protecciones antifalsificación configuradas por la aplicación.

No se definen rutas de vista previa, edición, reemplazo, compartición, búsqueda, auditoría o administración. La validación de archivos no incluye escaneo de malware; se trata de una limitación explícita del entorno de formación.
