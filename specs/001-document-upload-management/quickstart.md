# Guía rápida de validación del MVP

Guía para validar la carga, el acceso personal y la eliminación una vez implementado el plan. No sustituye las pruebas automatizadas.

## Requisitos previos

- SDK de .NET 11 instalado y dependencias restauradas.
- Windows con SQL Server LocalDB configurado para la aplicación.
- Directorio de almacenamiento local configurado fuera de `ContosoDashboard/wwwroot` y con permisos de escritura para el proceso.
- Cuenta de empleado de formación. Para comprobar el aislamiento, disponer de dos identidades de empleado en los datos de prueba.
- El proyecto usa EF Core 11.0.1, alineado con `net11.0`; restore, compilación y pruebas deben pasar antes de validar los escenarios.

## Compilar y ejecutar las pruebas focalizadas

Desde la raíz del repositorio:

```powershell
dotnet restore ContosoDashboard/ContosoDashboard.csproj
dotnet build ContosoDashboard/ContosoDashboard.csproj
dotnet test tests/ContosoDashboard.Tests/ContosoDashboard.Tests.csproj
```

**Resultado esperado**: compilación sin errores y pruebas focalizadas correctas. Las advertencias existentes, incluidas NU1903, deben revisarse y no confundirse con errores ni con una confirmación de compatibilidad oficial.

## Iniciar la aplicación

```powershell
dotnet run --project ContosoDashboard/ContosoDashboard.csproj
```

Iniciar sesión mediante la autenticación de formación existente como empleado. Abrir «Mis documentos».

## Escenarios de validación

1. **Carga válida**: cargar un único PDF permitido de menos de 25 MiB, con título y categoría y sin descripción. Comprobar que se muestra en la lista propia con fecha, tamaño y tipo.
2. **Metadatos obligatorios**: intentar cargar sin título y luego sin categoría. Cada intento debe rechazarse y no crear un documento disponible.
3. **Límite**: cargar un archivo de exactamente 26.214.400 bytes y otro de 26.214.401 bytes. El primero debe aceptarse si su formato es válido; el segundo debe rechazarse antes de estar disponible.
4. **Formato**: intentar una extensión no permitida y un archivo cuyo contenido no concuerde con una extensión permitida. Ambos deben rechazarse con explicación; el MIME declarado por el navegador no debe eludir la validación.
5. **Carga individual**: comprobar que la interfaz no admite procesar varios archivos como una única operación.
6. **Lista y descarga propias**: como propietario, comprobar que la lista contiene solo sus documentos y que puede descargar un archivo propio.
7. **Aislamiento directo**: como segundo empleado, usar directamente el identificador de descarga del documento del primero. El acceso debe denegarse sin entregar contenido ni metadatos ajenos. Confirmar que la lista del segundo sigue mostrando solo sus propios documentos.
8. **Eliminación confirmada**: cancelar la confirmación y verificar que no cambia nada. Repetir y confirmar; el documento debe dejar de aparecer y su archivo debe dejar de estar disponible.
9. **Denegación de eliminación**: como segundo empleado, intentar enviar directamente una eliminación para el identificador del primero. Debe denegarse y el documento del propietario debe seguir disponible.

**Resultado esperado**: las pruebas automatizadas cubren validación de tamaño/tipo y los casos de propietario frente a otro usuario para descarga y eliminación. Los intentos no autorizados no revelan el contenido ni metadatos del documento ajeno.

## Límite de seguridad

Este MVP de formación no escanea malware y no garantiza que un archivo sea seguro. No usar las cargas con datos sensibles ni presentar el flujo como apto para producción.

Para el modelo y sus invariantes, véase [data-model.md](./data-model.md); para los contratos internos y de entrega, véase [contracts/](./contracts/).
