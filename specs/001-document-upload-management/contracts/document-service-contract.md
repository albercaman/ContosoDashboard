# Contrato del servicio de documentos

Contrato interno de la aplicación Blazor Server; no añade una API pública independiente. El servicio obtiene la identidad autenticada del contexto de servidor y no acepta un propietario elegido por el cliente.

## `UploadAsync`

**Entrada**: un archivo, título, categoría y descripción opcional.
**Resultado**: documento creado o error de validación/carga explicable.

**Reglas**:

- Requiere usuario autenticado.
- Acepta exactamente un archivo de entre 1 y 26.214.400 bytes inclusive.
- Requiere título no vacío y categoría válida; la descripción puede omitirse.
- Comprueba la extensión y el formato real del contenido con la lista de [data-model.md](../data-model.md); rechaza discrepancias.
- Deriva el propietario de la identidad autenticada; no admite `OwnerUserId` en la entrada.
- Genera un nombre de almacenamiento interno y guarda fuera de `wwwroot`.
- Ante un error, no deja metadatos disponibles ni un archivo presentado como carga correcta.

## `GetMyDocumentsAsync`

**Entrada**: identidad autenticada y, opcionalmente, paginación sencilla si se requiere por la UI.
**Resultado**: solo metadatos de documentos cuyo propietario sea el usuario autenticado.

**Reglas**:

- La condición de propiedad se aplica en la consulta de persistencia, no después de recuperar todos los documentos.
- No admite búsqueda, filtros de proyecto/equipo ni acceso administrativo cruzado.
- La lista puede mostrar título, descripción, categoría, fecha, tamaño y tipo; nunca la ruta local.

## `DownloadAsync(documentId)`

**Entrada**: identificador del documento e identidad autenticada.
**Resultado**: flujo del archivo propio con nombre de descarga saneado, o resultado no autorizado/no encontrado sin metadatos ajenos.

**Reglas**:

- Comprueba simultáneamente identificador y propietario en el servidor antes de abrir el archivo.
- No recibe ni resuelve rutas suministradas por el cliente.
- Un fallo de almacenamiento devuelve un error seguro; nunca permite leer un documento ajeno.

## `DeleteAsync(documentId)`

**Entrada**: identificador del documento e identidad autenticada. La confirmación explícita es responsabilidad de la UI; cancelar no invoca el servicio.

**Resultado**: eliminado o error seguro.

**Reglas**:

- Comprueba propiedad en el servidor para cada solicitud directa.
- Si no existe o pertenece a otra persona, deniega sin divulgar metadatos.
- Si se produce un fallo antes de completar la eliminación, conserva el documento disponible; los pasos de archivo/base de datos deben permitir revertir el estado previo a la confirmación.

## Responsabilidades compartidas

- Los errores de tamaño, extensión, contenido, título o categoría se comunican claramente al usuario.
- No se registran contenido, credenciales, tokens ni datos personales innecesarios.
- No hay análisis antivirus/malware, roles avanzados, compartición, edición, sustitución, vista previa, búsqueda, auditoría ni informes en este contrato.
