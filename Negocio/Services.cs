using System.Security.Claims;
using System.Text;
using System.Net;
using Microsoft.Extensions.Caching.Memory;
using Datos;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.Extensions.Logging;
using Microsoft.EntityFrameworkCore;
namespace Negocio;
public interface IEmailService { Task SendAsync(string to,string subject,string body); }
public sealed class EmailService(SmtpEmailService smtp) : IEmailService { public Task SendAsync(string to,string subject,string body)=>smtp.SendAsync(to,subject,body); }
public record Result(bool Ok, string Message) { public static Result Success(string message="Operación realizada.")=>new(true,message); public static Result Fail(string message)=>new(false,message); }
public record UserInfo(string Id,string Name,string Email,string Role,bool Active,bool Locked,int FailedAttempts,DateTimeOffset? LockoutUntil);
public sealed class AuthService(UserManager<ApplicationUser> users, SignInManager<ApplicationUser> signIn, IEmailService email, ILogger<AuthService> logger, IdentityData data, IMemoryCache cache)
{
    public async Task<Result> RegisterAsync(string name,string address,string password)
    {
        name=name.Trim(); address=address.Trim();
        if(name.Length<2||name.Length>120||!char.IsLetter(name[0])||name.Any(c=>!(char.IsLetter(c)||c==' '||c=='-'||c=='\''))) return Result.Fail("Ingresa un nombre válido.");
        if(await users.FindByEmailAsync(address) is not null) return Result.Fail("El correo ya está registrado.");
        await using var tx=await data.BeginRegistrationAsync();
        try {
            var u=new ApplicationUser{FullName=name,Email=address,UserName=address,IsActive=true};
            var result=await users.CreateAsync(u,password); if(!result.Succeeded) return Explain(result);
            result=await users.AddToRoleAsync(u,"Cliente"); if(!result.Succeeded) return Explain(result);
            await tx.CommitAsync(); return Result.Success("Cuenta creada. Ya puedes iniciar sesión.");
        } catch(DbUpdateException) {return Result.Fail("No se pudo registrar. Comprueba que el correo no esté en uso.");}
    }
    public async Task<Result> LoginAsync(string address,string password,bool remember)
    {
        var u=await users.FindByEmailAsync(address.Trim());
        if(u is null) { _=users.PasswordHasher.VerifyHashedPassword(new ApplicationUser(),DummyHash,password); return Result.Fail("No se pudo iniciar sesión. Revisa tus datos o inténtalo más tarde."); }
        if(!u.IsActive) return Result.Fail("No se pudo iniciar sesión. Revisa tus datos o inténtalo más tarde.");
        var result=await signIn.CheckPasswordSignInAsync(u,password,true);
        if(!result.Succeeded) return Result.Fail("No se pudo iniciar sesión. Revisa tus datos o inténtalo más tarde.");
        await signIn.SignInAsync(u,new AuthenticationProperties{IsPersistent=remember,ExpiresUtc=DateTimeOffset.UtcNow.AddHours(remember?168:8),AllowRefresh=false});
        return Result.Success();
    }
    private static readonly string DummyHash=new PasswordHasher<ApplicationUser>().HashPassword(new ApplicationUser(),Guid.NewGuid().ToString());
    public Task LogoutAsync()=>signIn.SignOutAsync();
    private static readonly object RecoveryLock=new();
    public async Task ForgotAsync(string address,Func<string,string,string> makeLink)
    {
        var u=await users.FindByEmailAsync(address.Trim()); if(u is null||!u.IsActive) return;
        lock(RecoveryLock){
            var key="recover:"+u.Id;
            if(cache.TryGetValue(key,out _)) return;
            cache.Set(key,true,TimeSpan.FromMinutes(1));
        }
        try {
            var token=await users.GeneratePasswordResetTokenAsync(u);
            var encoded=WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(token));
            var link=makeLink(u.Id,encoded);
            var safe=WebUtility.HtmlEncode(link);
            var body=$"""
            <html lang="es"><body style="font-family:Arial,sans-serif;background:#f1f0ec;padding:24px;color:#252725">
            <div style="max-width:560px;margin:auto;background:#fff;border:1px solid #d9dad4">
            <div style="background:#252725;color:white;padding:24px;font-size:20px;font-weight:bold">Taller Norte</div>
            <div style="padding:30px"><p style="color:#9b3929;font-size:12px;letter-spacing:1px">SEGURIDAD DE TU CUENTA</p>
            <h1 style="font-size:26px">Restablece tu contraseña</h1><p>Recibimos una solicitud para cambiar la contraseña de tu cuenta.</p>
            <p style="margin:30px 0"><a href="{safe}" style="background:#9b3929;color:white;padding:14px 22px;text-decoration:none;border-radius:4px">Restablecer contraseña</a></p>
            <p>El enlace vence en 30 minutos y puede usarse una sola vez. Ábrelo en la computadora donde funciona Taller Norte.</p>
            <p style="font-size:12px;overflow-wrap:anywhere">Si el botón no funciona, copia este enlace: <a href="{safe}">{safe}</a></p>
            <hr style="border:0;border-top:1px solid #d9dad4"><p style="color:#62665f;font-size:13px">Si no solicitaste el cambio, ignora este mensaje. Tu contraseña permanecerá intacta.</p></div></div></body></html>
            """;
            await email.SendAsync(u.Email!,"Restablece tu contraseña | Taller Norte",body);
        } catch(Exception ex) {logger.LogWarning("No se pudo enviar recuperación. Tipo: {Type}",ex.GetType().Name);}
    }
    public async Task<bool> IsResetValidAsync(string id,string encoded)
    {
        var u=await users.FindByIdAsync(id); if(u is null||!u.IsActive) return false;
        try { var token=Encoding.UTF8.GetString(WebEncoders.Base64UrlDecode(encoded));
            return await users.VerifyUserTokenAsync(u,users.Options.Tokens.PasswordResetTokenProvider,UserManager<ApplicationUser>.ResetPasswordTokenPurpose,token);
        } catch(FormatException){return false;} catch(ArgumentException){return false;}
    }
    public async Task<Result> ResetAsync(string id,string encoded,string password)
    {
        var u=await users.FindByIdAsync(id); if(u is null||!u.IsActive) return Result.Fail("Enlace inválido o vencido.");
        string token; try {token=Encoding.UTF8.GetString(WebEncoders.Base64UrlDecode(encoded));} catch(FormatException){return Result.Fail("Enlace inválido o vencido.");}catch(ArgumentException){return Result.Fail("Enlace inválido o vencido.");}
        var result=await users.ResetPasswordAsync(u,token,password);
        return result.Succeeded?Result.Success("Contraseña actualizada. Inicia sesión nuevamente."):Explain(result);
    }
    public async Task<UserInfo?> ProfileAsync(ClaimsPrincipal principal)
    {
        var u=await users.GetUserAsync(principal); return u is null?null:await ToInfo(u,users);
    }
    public async Task<Result> ChangeAsync(ClaimsPrincipal principal,string current,string password)
    {
        var u=await users.GetUserAsync(principal); if(u is null||!u.IsActive) return Result.Fail("Sesión inválida.");
        var result=await users.ChangePasswordAsync(u,current,password);
        if(!result.Succeeded) return Explain(result);
        await signIn.SignOutAsync(); return Result.Success("Contraseña actualizada. Inicia sesión nuevamente.");
    }
    public static async Task<UserInfo> ToInfo(ApplicationUser u,UserManager<ApplicationUser> manager)=>new(u.Id,u.FullName,u.Email??"",string.Join(", ",await manager.GetRolesAsync(u)),u.IsActive,await manager.IsLockedOutAsync(u),u.AccessFailedCount,u.LockoutEnd);
    public static Result Explain(IdentityResult result)=>Result.Fail(string.Join(" ",result.Errors.Select(e=>e.Code switch {"DuplicateEmail" or "DuplicateUserName"=>"El correo ya está registrado.","InvalidToken"=>"Enlace inválido o vencido.","PasswordMismatch"=>"La contraseña actual no es correcta.","PasswordTooShort"=>"La contraseña debe tener al menos 8 caracteres.","PasswordRequiresDigit"=>"Incluye un número.","PasswordRequiresUpper"=>"Incluye una mayúscula.","PasswordRequiresLower"=>"Incluye una minúscula.","ConcurrencyFailure"=>"La cuenta cambió durante la operación. Intenta otra vez.",_=>"No se pudo completar la operación. Revisa los datos."})));
}
public sealed class AdminService(IdentityData data,UserManager<ApplicationUser> users)
{
    public async Task<List<UserInfo>> ListAsync(){var list=new List<UserInfo>(); foreach(var u in await data.ListAsync()) list.Add(await AuthService.ToInfo(u,users));return list;}
    // Desbloquear intentos no cambia el rol ni la habilitación administrativa.
    public async Task<Result> UnlockAsync(ClaimsPrincipal actor,string id)
    {
        await using var tx=await data.BeginAdminChangeAsync();
        var current=await users.GetUserAsync(actor);
        if(current is null||!current.IsActive||!await users.IsInRoleAsync(current,"Administrador"))
            return Result.Fail("No autorizado.");
        var u=await users.FindByIdAsync(id);
        if(u is null) return Result.Fail("Usuario inexistente.");
        if(!u.IsActive) return Result.Fail("Primero habilita la cuenta. El desbloqueo no cambia su estado administrativo.");
        if(!await users.IsLockedOutAsync(u)) return Result.Success("La cuenta no está bloqueada temporalmente.");
        var result=await users.ResetAccessFailedCountAsync(u);
        if(!result.Succeeded) return AuthService.Explain(result);
        result=await users.SetLockoutEndDateAsync(u,null);
        if(!result.Succeeded) return AuthService.Explain(result);
        await tx.CommitAsync();
        return Result.Success("Cuenta desbloqueada. Ya puede iniciar sesión con su contraseña correcta.");
    }
    public async Task<Result> UpdateAsync(ClaimsPrincipal actor,string id,string role,bool active)
    {
        if(role is not ("Cliente" or "Administrador")) return Result.Fail("Rol inválido.");
        await using var tx=await data.BeginAdminChangeAsync();
        var current=await users.GetUserAsync(actor);
        if(current is null||!current.IsActive||!await users.IsInRoleAsync(current,"Administrador")) return Result.Fail("No autorizado.");
        var u=await users.FindByIdAsync(id); if(u is null) return Result.Fail("Usuario inexistente.");
        var old=await users.GetRolesAsync(u); bool wasAdmin=old.Contains("Administrador");
        if(wasAdmin&&u.IsActive&&(!active||role!="Administrador")&&await data.CountActiveAdminsAsync()<=1) return Result.Fail("Debe permanecer al menos un administrador activo.");
        if(old.Count==1&&old[0]==role&&u.IsActive==active) return Result.Success("No hay cambios.");
        if(!old.Contains(role)){var add=await users.AddToRoleAsync(u,role);if(!add.Succeeded)return AuthService.Explain(add);}
        var remove=old.Where(x=>x!=role).ToArray();if(remove.Length>0){var rr=await users.RemoveFromRolesAsync(u,remove);if(!rr.Succeeded)return AuthService.Explain(rr);}
        u.IsActive=active; var result=await users.UpdateAsync(u);if(!result.Succeeded)return AuthService.Explain(result);
        result=await users.UpdateSecurityStampAsync(u);if(!result.Succeeded)return AuthService.Explain(result);
        await tx.CommitAsync();return Result.Success("Usuario actualizado. Los cambios se aplican a sus sesiones.");
    }
}
