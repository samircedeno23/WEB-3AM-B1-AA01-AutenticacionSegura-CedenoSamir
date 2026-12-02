using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using System.Data;
namespace Datos;
public sealed class IdentityData(AppDbContext db, UserManager<ApplicationUser> users, RoleManager<IdentityRole> roles)
{
    public Task<List<ApplicationUser>> ListAsync() => db.Users.AsNoTracking().OrderBy(x=>x.FullName).ThenBy(x=>x.Email).ToListAsync();
    public Task<int> CountActiveAdminsAsync() => (from u in db.Users join ur in db.UserRoles on u.Id equals ur.UserId join r in db.Roles on ur.RoleId equals r.Id where u.IsActive && r.NormalizedName == "ADMINISTRADOR" select u.Id).CountAsync();
    public async Task<IDbContextTransaction> BeginAdminChangeAsync()
    {
        var tx = await db.Database.BeginTransactionAsync(IsolationLevel.Serializable);
        try {
            await db.Database.ExecuteSqlRawAsync("DECLARE @result int; EXEC @result = sp_getapplock @Resource = N'AA01_AdminChanges', @LockMode = 'Exclusive', @LockOwner = 'Transaction', @LockTimeout = 10000; IF @result < 0 THROW 51000, 'No se obtuvo bloqueo administrativo', 1;");
            return tx;
        } catch { await tx.DisposeAsync(); throw; }
    }
    public Task<IDbContextTransaction> BeginRegistrationAsync() => db.Database.BeginTransactionAsync();
    public Task MigrateAsync() => db.Database.MigrateAsync();
    public async Task SeedAsync(string? email, string? password)
    {
        foreach(var role in new[]{"Cliente","Administrador"}) if(!await roles.RoleExistsAsync(role)) Ensure(await roles.CreateAsync(new IdentityRole(role)));
        if(await CountActiveAdminsAsync()>0) return;
        if(string.IsNullOrWhiteSpace(email)||string.IsNullOrWhiteSpace(password)) throw new InvalidOperationException("Configura Seed:AdminEmail y Seed:AdminPassword en Presentacion/.env o mediante User Secrets.");
        var existing=await users.FindByEmailAsync(email);
        if(existing is not null) throw new InvalidOperationException("El correo de administrador inicial ya existe. Selecciona un correo nuevo; no se elevan cuentas existentes automáticamente.");
        await using var tx=await BeginAdminChangeAsync();
        if(await CountActiveAdminsAsync()>0) return;
        var user=new ApplicationUser{UserName=email,Email=email,FullName="Administrador inicial",IsActive=true,EmailConfirmed=true};
        Ensure(await users.CreateAsync(user,password));
        Ensure(await users.AddToRoleAsync(user,"Administrador"));
        await tx.CommitAsync();
    }
    private static void Ensure(IdentityResult result) {if(!result.Succeeded) throw new InvalidOperationException(string.Join("; ",result.Errors.Select(x=>x.Code)));}
}
