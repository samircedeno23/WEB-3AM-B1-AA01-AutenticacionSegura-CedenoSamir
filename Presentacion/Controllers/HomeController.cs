using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Negocio;
namespace Presentacion.Controllers;
[Authorize] public sealed class HomeController(AuthService service):Controller
{
 public async Task<IActionResult> Index(){var profile=await service.ProfileAsync(User);return profile is null?Challenge():View(profile);}
}
