# AA01 · Autenticación Segura / Taller Norte — V5
Proyecto académico de Programación Web I, ITS Cordillera. Marca ficticia. Independiente de AD01.

## Inicio rápido: Visual Studio (sin PowerShell)
1. Clona o descarga este repositorio y extrae los archivos en una carpeta normal. Copia `Presentacion/.env.example` como `Presentacion/.env`. Completa localmente `Seed__AdminPassword` con una contraseña de prueba propia y, para el correo, `Smtp__Email` y `Smtp__Password` con tus credenciales de aplicación. No publiques ese archivo.
2. En Visual Studio Installer verifica la carga **ASP.NET y desarrollo web**, SDK .NET 8 y SQL Server Express LocalDB. No necesitas instalar SSMS para ejecutar. .NET 8 se conserva por compatibilidad con la clase; su soporte terminó el 10/11/2026.
3. Abre `AutenticacionSegura.sln`. Clic derecho sobre `Presentacion` > Establecer como proyecto de inicio. Selecciona el perfil `AutenticacionSegura` y presiona F5. Acepta el certificado HTTPS de desarrollo si Visual Studio lo solicita.
4. Al iniciar, el sistema crea la base `AA01Autenticacion` en `(localdb)\MSSQLLocalDB`, aplica migraciones y crea roles y el administrador inicial. URL: `https://localhost:7181`.
5. El administrador inicial ficticio es `admin@example.test` si mantienes el valor de ejemplo. Utiliza la contraseña de prueba que hayas configurado en tu `.env` local.
6. En el panel **Usuarios**, pulsa **Probar correo** y confirma. Revisa el buzón del remitente. Registra un cliente con una dirección de prueba a la que tengas acceso y prueba «Olvidaste tu contraseña»; abre el enlace en la misma PC.

Si el proyecto no arranca por SQL Server, instala LocalDB o modifica `ConnectionStrings__DefaultConnection` en `Presentacion/.env` para usar tu instancia (por ejemplo, `Server=.\SQLEXPRESS;Database=AA01Autenticacion;Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=False`). No borres una base con datos que necesitas. Si falta el SDK, instálalo desde Visual Studio Installer. Si falla la restauración, verifica conexión a NuGet. La migración inicial se escribió manualmente y todavía debe probarse en SQL Server. `Scripts/Database.sql` es una alternativa manual con historial de migración; no es necesario ejecutarlo normalmente.

## Dos paquetes: privado y entrega
- **Privado:** tiene `Presentacion/.env` con la cuenta Gmail y contraseña de aplicación suministradas, además de las credenciales ficticias del administrador local. Solo se lee automáticamente en Development, no se copia al publicar y está excluido por `.gitignore`. El `.env` **no está cifrado**. No compartas el ZIP privado. Revoca la contraseña de aplicación ya compartida y reemplázala localmente cuando sea posible.
- **Entrega/GitHub:** no contiene `.env` ni credenciales reales. Incluye `.env.example`: copia ese archivo como `.env` dentro de Presentacion y completa los datos localmente (o usa User Secrets). El docente debe configurar sus propias credenciales si clona el repositorio. No subas capturas de secretos, el ZIP privado ni la base de datos.

## Correo real
El remitente debe tener verificación de dos pasos y contraseña de aplicación. Revoca cualquier contraseña que hayas compartido y crea otra; sustituye su valor en el .env local. Gmail SMTP usa `smtp.gmail.com:587` con STARTTLS. El enlace local no funciona en otro dispositivo: abre el correo en la PC donde se ejecuta la web. El enlace usa App:BaseUrl, no el Host de la solicitud. Para producción debe ser una URL HTTPS pública configurada explícitamente, AllowedHosts y proxy de confianza, certificado válido y secretos externos. Si no llega, revisar spam, correo remitente, contraseña de aplicación, conectividad al puerto 587 y consola (solo se registra el tipo de error, nunca el token). No se simula envío. Para mantener una respuesta genérica, la confirmación no demuestra que se entregó un correo: la recepción debe verificarse.

## Arquitectura
- Presentacion: MVC, Razor, modelos de entrada, autorización y UI. Program.cs compone dependencias.
- Negocio: AuthService, AdminService, IEmailService, validaciones y reglas; usa UserManager/SignInManager, sin SQL en controladores.
- Datos: AppDbContext, ApplicationUser, migraciones, transacciones, inicialización y transporte SMTP.

ASP.NET Core Identity crea hashes PBKDF2 con sal; no hay contraseñas en texto plano. Correo único también en índice de base de datos. Token de 30 minutos y uso único mediante actualización del security stamp al cambiar contraseña. Cookie HttpOnly/Secure/SameSite=Lax, sesión 8 h, Recordarme 7 días, sin renovación deslizante. El security stamp se comprueba en cada petición; una cuenta deshabilitada o con rol modificado pierde sesiones previas. Logout borra la cookie del navegador actual (no revoca todas las sesiones de otros dispositivos). El bloqueo de 5 intentos dura 15 minutos. Los formularios POST usan antiforgery; el rol del registro nunca viene del formulario. Un bloqueo de aplicación de SQL Server serializa cambios administrativos y protege al último administrador activo. Recuperación limitada a 5 solicitudes/10 min por IP y 1 por cuenta por minuto (memoria del proceso); login limitado a 40 solicitudes/5 min por IP, además del bloqueo por cuenta.

## Usuarios de prueba
- Administrador: `admin@example.test` (ejemplo ficticio; contraseña configurada en el .env privado o por User Secrets).
- Cliente: registra `cliente@example.test` para pruebas de roles. Para probar correo real, registra una dirección de prueba a la que tengas acceso. Usa una contraseña exclusiva de prueba con 8+ caracteres, mayúscula, minúscula y número. No subas la contraseña al repositorio.
- Las credenciales de seeding solo se necesitan para la creación inicial. Cambiar Seed:AdminPassword después no cambia la contraseña del usuario creado.

## Entrega
Repositorio de entrega: `WEB-3AM-B1-AA01-AutenticacionSegura-CedenoSamir` (tercero A matutino). Subir el contenido de esta carpeta (no .vs/bin/obj ni secretos). Incluir README, código, migración, script SQL y PDF de uso de IA. Completar las pruebas de Documentacion/Pruebas.md con evidencia anonimizada. Revisar el tercer elemento de entrega con el docente: el PDF original dice tres, pero enumera dos explícitamente. La consigna no indica fecha de entrega.

## Estado de verificación
El estudiante informó el 1 de diciembre de 2026 que las tres capas compilaron (3 correctas, 0 errores) en la versión anterior a V5 con Visual Studio Community 2026, .NET 8.0.428 y SQL Server LocalDB. Confirmó registro, correos duplicados, contraseñas inválidas, inicio y cierre de sesión, correo real y recuperación, rechazo de tokens, restricciones de roles, cambio de contraseña y persistencia entre pestañas. Observó bloqueo temporal. V5 incorpora mensajes orientativos de intentos y desbloqueo administrativo; falta confirmar sus pruebas específicas. No se ha recompilado esta copia consolidada en el entorno de generación. Consultar `Documentacion/Pruebas.md` para los casos detallados y adjuntar evidencias anonimizadas propias.
