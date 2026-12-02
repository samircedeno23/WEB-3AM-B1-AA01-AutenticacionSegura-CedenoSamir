# Registro de IA (borrador para completar)
Herramienta: ChatGPT (GPT-6.2). Fecha: 26 de noviembre de 2026, Ecuador.

## Solicitudes reales (extractos)
- «Audita este trabajo» — revisión de la consigna PDF y alcance funcional.
- «necesito que me dejes todos los archivos necesarios para poder realizar el trabajo»; «todas las validaciones, un dashboard no tan avanzado pero con carácter» — generación del proyecto inicial, diseño y documentación. Se omite cualquier credencial aportada.

## Apoyo y decisiones
Arquitectura, modelos, controladores, servicios, Identity, migración y SQL, correo, Razor/CSS, configuración y lista de pruebas. Se optó por .NET 8 por compatibilidad con VS2022, marca ficticia Taller Norte, duración de cookies/tokens, política de bloqueo y User Secrets. No se realizó ejecución local, compilación ni prueba SMTP. El estudiante debe revisar, corregir y sustentar el código, completar resultados reales, y añadir cualquier prompt posterior.

## Fuentes consultadas
- ITS Cordillera, WEB_AA01_AutenticacionSegura.pdf, pp. 1–4.
- Microsoft Learn, Configure ASP.NET Core Identity: https://learn.microsoft.com/en-us/aspnet/core/security/authentication/identity-configuration?view=aspnetcore-10.0
- Microsoft, versiones .NET: https://dotnet.microsoft.com/en-us/download/dotnet
- NuGet, EF Core SQL Server 8.0.34: https://www.nuget.org/packages/Microsoft.EntityFrameworkCore.SqlServer/8.0.34
- NuGet, Identity EF Core 8.0.34: https://www.nuget.org/packages/Microsoft.AspNetCore.Identity.EntityFrameworkCore/8.0.34

## Verificaciones propias del estudiante (pendientes)
Anotar qué se compiló, qué correcciones se hicieron, qué pruebas se ejecutaron y resultados observados. Adjuntar evidencia de correo recibido y enlace utilizado, sin mostrar token ni datos personales. No declarar pruebas aprobadas que no se hayan realizado.

## Revisión V2 — solicitudes adicionales reales (extractos)
- «Necesito que audites bien lo que acabas de entregar, veas si falta algo».
- «Realiza los cambios»; «no quiero escuchar ningún script»; «si puedes colocar los datos en un archivo .env ...».
Cambios: .env solo en Development y dos paquetes, eliminación de scripts PowerShell, correo HTML, prueba SMTP desde el panel, validación previa de tokens, límites de solicitudes, controles de contraseña, confirmaciones, paginación y estados diferenciados. Se omiten credenciales reales.
Verificaciones de IA: sintaxis JavaScript con Node, JSON/XML, integridad ZIP, exclusión de secretos del paquete de entrega. No hubo compilación .NET, SQL Server ni envío SMTP (DNS externo no disponible).
Fuentes adicionales: https://learn.microsoft.com/es-es/dotnet/api/system.net.mail.smtpclient.sendmailasync?view=net-8.0 y https://www.nuget.org/packages/Microsoft.EntityFrameworkCore.SqlServer/8.0.34


## Revisión V5 — 1 de diciembre de 2026
Solicitud real (extracto): «no hay un mensaje que me diga cuántos intentos me quedan»; «el administrador no me puede desbloquear la cuenta»; «el diseño también hay que mejorarlo un poco».
Apoyo: acción administrativa de desbloqueo protegida por rol y antiforgery, reinicio del contador y fecha de bloqueo mediante Identity, aviso orientativo por navegador sin revelar existencia de cuenta, ajustes visuales de Razor y CSS. Se mantienen SMTP, recuperación, cookies y persistencia. Fuente: Microsoft Learn, UserManager (ASP.NET Core 8): https://learn.microsoft.com/es-es/dotnet/api/microsoft.aspnetcore.identity.usermanager-1?view=aspnetcore-8.0 . Repetir las pruebas en Windows y actualizar el PDF de IA con resultados y evidencias propias.

## Consolidación para entrega (3AM)
Solicitud: publicar el proyecto completo sin credenciales SMTP reales, conforme a la consigna. Se integraron los archivos de V2, V4 y la actualización V5, se revisó la exclusión de secretos y se actualizó el README. No se modificó la lógica funcional. El estudiante reportó compilación exitosa de las tres capas y pruebas de las funciones principales en versiones anteriores; faltan pruebas específicas del desbloqueo V5 y sus evidencias. No se afirma una nueva compilación del paquete consolidado.
