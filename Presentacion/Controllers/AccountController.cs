using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Negocio;
using Presentacion.Models;
namespace Presentacion.Controllers;
public sealed class AccountController(AuthService service,IConfiguration configuration,IOptions<IdentityOptions> identityOptions):Controller
{
 [AllowAnonymous,HttpGet] public IActionResult Login()=>User.Identity?.IsAuthenticated==true?RedirectToAction("Index","Home"):View(new LoginForm());
 [AllowAnonymous,HttpPost,EnableRateLimiting("login")]
 public async Task<IActionResult> Login(LoginForm form)
 {
     if(!ModelState.IsValid)return View(form);
     var r=await service.LoginAsync(form.Email,form.Password,form.Remember);
     if(!r.Ok)
     {
         ModelState.AddModelError("",r.Message);
         // Contador orientativo de este navegador, igual para cualquier correo.
         // No consulta ni expone el estado real de una cuenta al público.
         ViewData["LoginAttemptNotice"]=RecordLoginFailure(form.Email);
         return View(form);
     }
     TempData.Remove("LoginAttemptFeedback");
     return RedirectToAction("Index","Home");
 }
 private string RecordLoginFailure(string address)
 {
     var policy=identityOptions.Value.Lockout;
     var limit=Math.Max(1,policy.MaxFailedAccessAttempts);
     var minutes=Math.Max(1,(int)Math.Ceiling(policy.DefaultLockoutTimeSpan.TotalMinutes));
     var key=Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(address.Trim().ToUpperInvariant())));
     var now=DateTimeOffset.UtcNow.ToUnixTimeSeconds();
     var count=0;
     var started=now;
     var previous=(TempData.Peek("LoginAttemptFeedback") as string)?.Split('|');
     if(previous is { Length:3 } && previous[0]==key && int.TryParse(previous[1],out var oldCount) && long.TryParse(previous[2],out var timestamp) && timestamp<=now && now-timestamp<minutes*60L)
     {
         count=Math.Clamp(oldCount,0,limit);
         started=timestamp;
     }
     if(count<limit){count++;started=now;}
     TempData["LoginAttemptFeedback"]=$"{key}|{count}|{started}";
     var remaining=limit-count;
     return remaining>0
         ? $"Intentos restantes estimados en este navegador: {remaining} de {limit}. El bloqueo real depende del historial de la cuenta."
         : $"Has alcanzado {limit} intentos en este navegador. Si la cuenta ha alcanzado el límite, el acceso se bloquea durante {minutes} minutos. Puedes esperar, recuperar tu contraseña o solicitar el desbloqueo al administrador.";
 }

 [AllowAnonymous,HttpGet] public IActionResult Register()=>View(new RegisterForm());
 [AllowAnonymous,HttpPost] public async Task<IActionResult> Register(RegisterForm form){if(!ModelState.IsValid)return View(form);var r=await service.RegisterAsync(form.Name,form.Email,form.Password);if(!r.Ok){ModelState.AddModelError("",r.Message);return View(form);}TempData["Success"]=r.Message;return RedirectToAction(nameof(Login));}
 [Authorize,HttpPost] public async Task<IActionResult> Logout(){await service.LogoutAsync();return RedirectToAction(nameof(Login));}
 [AllowAnonymous,HttpGet] public IActionResult Forgot()=>View(new ForgotForm());
 [AllowAnonymous,HttpPost,EnableRateLimiting("recovery")] public async Task<IActionResult> Forgot(ForgotForm form){if(!ModelState.IsValid)return View(form);await service.ForgotAsync(form.Email,(id,token)=>{var baseUrl=configuration["App:BaseUrl"]??throw new InvalidOperationException("BaseUrl no configurada");return baseUrl.TrimEnd('/')+Url.Action(nameof(Reset),"Account",new{id,token});});return RedirectToAction(nameof(ForgotSent));}
 [AllowAnonymous,HttpGet] public IActionResult ForgotSent()=>View();
 [AllowAnonymous,HttpGet] public async Task<IActionResult> Reset(string? id,string? token){if(string.IsNullOrWhiteSpace(id)||string.IsNullOrWhiteSpace(token)||id.Length>450||token.Length>4096||!await service.IsResetValidAsync(id,token)){Response.StatusCode=400;return View("InvalidReset");}return View(new ResetForm{Id=id,Token=token});}
 [AllowAnonymous,HttpPost] public async Task<IActionResult> Reset(ResetForm form){if(!ModelState.IsValid)return View(form);var r=await service.ResetAsync(form.Id,form.Token,form.Password);if(!r.Ok){ModelState.AddModelError("",r.Message);return View(form);}TempData["Success"]=r.Message;return RedirectToAction(nameof(Login));}
 [AllowAnonymous,HttpGet] public IActionResult Denied(){Response.StatusCode=403;return View();}
 [AllowAnonymous] public IActionResult Error(){Response.StatusCode=500;return View();}
}
