using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Negocio;
using Presentacion.Models;
namespace Presentacion.Controllers;
[Authorize] public sealed class ProfileController(AuthService service):Controller
{
 [HttpGet] public async Task<IActionResult> Index(){var profile=await service.ProfileAsync(User);return profile is null?Challenge():View(profile);}
 [HttpGet] public IActionResult Change()=>View(new ChangeForm());
 [HttpPost] public async Task<IActionResult> Change(ChangeForm form){if(!ModelState.IsValid)return View(form);var r=await service.ChangeAsync(User,form.Current,form.Password);if(!r.Ok){ModelState.AddModelError("",r.Message);return View(form);}TempData["Success"]=r.Message;return RedirectToAction("Login","Account");}
}
