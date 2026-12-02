using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Negocio;
using Presentacion.Models;
namespace Presentacion.Controllers;
[Authorize(Roles="Administrador")] public sealed class AdminController(AdminService service,IEmailService email,IConfiguration configuration,ILogger<AdminController> logger):Controller
{
 [HttpGet] public async Task<IActionResult> Index(string? q,string? status,int page=1){var list=await service.ListAsync();ViewBag.Total=list.Count;ViewBag.Active=list.Count(x=>x.Active);ViewBag.Admins=list.Count(x=>x.Role.Contains("Administrador")&&x.Active);ViewBag.Q=q;ViewBag.Status=status; if(!string.IsNullOrWhiteSpace(q))list=list.Where(x=>x.Name.Contains(q,StringComparison.OrdinalIgnoreCase)||x.Email.Contains(q,StringComparison.OrdinalIgnoreCase)).ToList();if(status=="active")list=list.Where(x=>x.Active&&!x.Locked).ToList();if(status=="inactive")list=list.Where(x=>!x.Active).ToList();if(status=="locked")list=list.Where(x=>x.Active&&x.Locked).ToList();var pages=Math.Max(1,(list.Count+9)/10);page=Math.Clamp(page,1,pages);ViewBag.Page=page;ViewBag.Pages=pages;return View(list.Skip((page-1)*10).Take(10).ToList());}
 [HttpPost] public async Task<IActionResult> Update(AdminForm form,string? q,string? status,int page=1){if(!ModelState.IsValid||!form.Active.HasValue){TempData["Error"]="Datos no válidos.";return RedirectToAction(nameof(Index),new{q,status,page});}var r=await service.UpdateAsync(User,form.Id,form.Role,form.Active.Value);TempData[r.Ok?"Success":"Error"]=r.Message;return RedirectToAction(nameof(Index),new{q,status,page});}
 [HttpPost,ValidateAntiForgeryToken]
 public async Task<IActionResult> Unlock(string? id,string? q,string? status,int page=1)
 {
     if(string.IsNullOrWhiteSpace(id)||id.Length>450){TempData["Error"]="Usuario no válido.";return RedirectToAction(nameof(Index),new{q,status,page});}
     var r=await service.UnlockAsync(User,id);
     TempData[r.Ok?"Success":"Error"]=r.Message;
     return RedirectToAction(nameof(Index),new{q,status,page});
 }
 [HttpPost,EnableRateLimiting("recovery")] public async Task<IActionResult> TestEmail(){var address=configuration["Smtp:Email"];if(string.IsNullOrWhiteSpace(address)){TempData["Error"]="Falta configurar el remitente SMTP.";return RedirectToAction(nameof(Index));}try{await email.SendAsync(address,"Prueba SMTP | Taller Norte","<h2>Conexión SMTP de Taller Norte</h2><p>Este mensaje confirma que Gmail aceptó el envío de prueba. Verifica su recepción en tu buzón.</p>");TempData["Success"]="Gmail aceptó el envío de prueba. Revisa el buzón y spam para verificar recepción.";}catch(Exception ex){logger.LogWarning("Prueba SMTP fallida: {Type}",ex.GetType().Name);TempData["Error"]="No se pudo enviar. Comprueba internet, el remitente y la contraseña de aplicación.";}return RedirectToAction(nameof(Index));}
}
