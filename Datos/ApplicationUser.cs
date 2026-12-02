using Microsoft.AspNetCore.Identity;
namespace Datos;
public sealed class ApplicationUser : IdentityUser
{
    public string FullName { get; set; } = "";
    public bool IsActive { get; set; } = true;
}
