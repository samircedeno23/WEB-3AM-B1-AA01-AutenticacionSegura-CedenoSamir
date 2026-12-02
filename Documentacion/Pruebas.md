# Matriz de pruebas AA01
Todos los resultados están pendientes. No marcar hasta comprobar en el navegador y SQL Server. Capturas: ocultar correo real, contraseñas, tokens, cookies y claves.

| Nº | Pasos | Resultado esperado | Estado |
|---|---|---|---|
| 1 | Registrar nombre, correo nuevo y contraseña válida; consultar AspNetUsers y AspNetUserRoles | Cliente persistido | Pendiente |
| 2 | Registrar el mismo correo y probar contraseña corta | Rechazo visible | Pendiente |
| 3 | Login válido; cerrar sesión; abrir /Profile | Requiere nuevo login | Pendiente |
| 4 | Ingresar 5 contraseñas incorrectas con cuenta de prueba; probar contraseña válida | Error genérico; bloqueo 15 min | Pendiente |
| 5 | Solicitar recuperación de correo controlado, revisar bandeja | Correo real con enlace | Pendiente |
| 6 | Abrir enlace en PC local; cambiar contraseña; login | Nueva contraseña funciona, anterior no | Pendiente |
| 7 | Alterar token, reutilizar enlace y probar otro tras 30 minutos | Todos rechazados | Pendiente |
| 8 | Entrar como Cliente y abrir /Admin/Index directamente | 403 / acceso denegado | Pendiente |
| 9 | Admin modifica rol y estado de un segundo usuario; probar sesión anterior | Se revoca y se aplican cambios | Pendiente |
| 10 | Intentar POST a /Admin/Update como Cliente con rol Administrador | Rechazo, sin cambio en BD | Pendiente |
| 11 | Cambiar contraseña con actual incorrecta | No cambia | Pendiente |
| 12 | Login normal, actualizar y abrir otra pestaña del mismo perfil | Conserva sesión | Pendiente |
| 13 | Abrir incógnito | Solicita login | Pendiente |
| 14 | Login con Recordarme; revisar caducidad en DevTools; logout | Cookie persistente hasta 7 días; logout impide acceso | Pendiente |

## Adicionales
- Intentar deshabilitar o degradar al último administrador: rechazo.
- Enviar POST sin antiforgery: 400.
- Revisar propiedades de cookie en DevTools sin copiar su valor: HttpOnly, Secure, SameSite=Lax.
- Revisar base de datos con consulta de abajo sin seleccionar hashes ni secretos. El comportamiento al cerrar el navegador depende de restauración de sesiones.
- Probar SMTP sin credencial y comprobar que no se imprime el enlace ni se muestra la existencia de la cuenta; restaurar configuración.
- Probar actualización simultánea de administradores en dos sesiones.
- Verificar sesión de cuenta deshabilitada y de cuenta cuyo rol fue modificado: siguiente petición requiere reautenticación.

```sql
SELECT u.FullName, u.IsActive, r.Name AS Rol,
CASE WHEN u.PasswordHash IS NOT NULL THEN 'Hash presente' ELSE 'Sin hash' END AS Proteccion
FROM AspNetUsers u JOIN AspNetUserRoles ur ON u.Id=ur.UserId JOIN AspNetRoles r ON ur.RoleId=r.Id;
```

## Evidencias pendientes
Añadir fecha, entorno, resultado observado y capturas anonimizadas. Para token vencido, esperar más de 30 minutos o reducir temporalmente la configuración SOLO para prueba y restaurarla. La prueba 10 debe comprobar tanto GET como POST; utilizar herramientas de desarrollo únicamente sobre tu instancia local.

## Pruebas adicionales V2 (pendientes de ejecución)
- Probar correo en el panel: verificar recepción real, no solo confirmación SMTP.
- Token inválido o usado: GET muestra pantalla de enlace no disponible.
- Dos cuentas distintas: comprobar que una cuenta deshabilitada pierde su sesión.
- Omitir Active en POST administrativo: rechazar sin modificar estado.
- Bloqueo temporal aparece distinto de deshabilitada.
- Mostrar/ocultar contraseña, indicador, confirmación, navegación móvil.
- Comprobar que el ZIP de entrega y Git no incluyen .env ni credenciales reales.


## Revisión V5 — desbloqueo y avisos (repetir tras actualizar)
- Cliente nuevo: cinco contraseñas incorrectas en el mismo navegador. El aviso orientativo baja de 4 a 0; la cuenta queda bloqueada por Identity durante 15 minutos. Probar contraseña correcta antes del desbloqueo: rechazada.
- En otra ventana, con un administrador distinto, abrir Usuarios: localizar estado Bloqueo temporal y hora de fin; pulsar Desbloquear cuenta, confirmar y comprobar que la cuenta conserva su rol y está habilitada. Iniciar sesión con la contraseña correcta en la ventana del cliente.
- Después del desbloqueo, repetir intentos erróneos: el bloqueo vuelve a activarse al alcanzar cinco; confirmar que Identity mantiene su política.
- Deshabilitar una cuenta: no aparece desbloqueo de intentos; habilitarla no modifica por sí solo un bloqueo temporal previo. No se permite cambiar roles ni desbloquear desde un cliente o sin antiforgery.
- Probar un correo inexistente y uno válido: el mensaje de error y el aviso del navegador no revelan la existencia ni el estado real de la cuenta. El contador es orientativo, temporal y no sustituye los intentos persistidos en SQL Server. Puede diferir al cambiar de correo/navegador, esperar, o tras desbloqueo administrativo; se borra al iniciar sesión correctamente.
- Volver a verificar recuperación, cambio de contraseña, cierre de sesión y administración; revisar pantalla móvil y escritorio.

Resultados: pendientes de repetir en Windows tras la V5. El estudiante informó que en V4 observó bloqueo temporal, registro, duplicados, login/logout, correo, recuperación, rechazo de tokens, roles, acceso denegado, contraseña actual incorrecta y persistencia. Adjuntar evidencias propias; no asumir que se aprobaron las pruebas de expiración exacta ni caducidad de Recordarme sin medición.
