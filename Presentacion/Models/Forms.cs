using System.ComponentModel.DataAnnotations;
namespace Presentacion.Models;
public class LoginForm {
 [Required(ErrorMessage="Ingresa tu correo."),EmailAddress(ErrorMessage="Correo inválido."),StringLength(256)] public string Email {get;set;}="";
 [Required(ErrorMessage="Ingresa tu contraseña."),StringLength(128),DataType(DataType.Password)] public string Password {get;set;}="";
 public bool Remember {get;set;}
}
public class RegisterForm {
 [Required(ErrorMessage="Ingresa tu nombre."),StringLength(120,MinimumLength=2,ErrorMessage="Nombre de 2 a 120 caracteres."),RegularExpression(@"^[\p{L}][\p{L} '-]*$",ErrorMessage="Usa letras, espacios, guiones o apóstrofos.")] public string Name {get;set;}="";
 [Required(ErrorMessage="Ingresa tu correo."),EmailAddress(ErrorMessage="Correo inválido."),StringLength(256)] public string Email {get;set;}="";
 [Required(ErrorMessage="Ingresa una contraseña."),StringLength(128,MinimumLength=8,ErrorMessage="Usa entre 8 y 128 caracteres."),DataType(DataType.Password)] public string Password {get;set;}="";
 [Required(ErrorMessage="Confirma la contraseña."),Compare(nameof(Password),ErrorMessage="Las contraseñas no coinciden."),DataType(DataType.Password)] public string Confirm {get;set;}="";
}
public class ForgotForm { [Required(ErrorMessage="Ingresa tu correo."),EmailAddress(ErrorMessage="Correo inválido."),StringLength(256)] public string Email {get;set;}=""; }
public class ResetForm {
 [Required,StringLength(450)] public string Id {get;set;}="";
 [Required,StringLength(4096)] public string Token {get;set;}="";
 [Required(ErrorMessage="Ingresa una contraseña."),StringLength(128,MinimumLength=8,ErrorMessage="Usa entre 8 y 128 caracteres."),DataType(DataType.Password)] public string Password {get;set;}="";
 [Required(ErrorMessage="Confirma la contraseña."),Compare(nameof(Password),ErrorMessage="Las contraseñas no coinciden."),DataType(DataType.Password)] public string Confirm {get;set;}="";
}
public class ChangeForm {
 [Required(ErrorMessage="Ingresa tu contraseña actual."),StringLength(128),DataType(DataType.Password)] public string Current {get;set;}="";
 [Required(ErrorMessage="Ingresa una contraseña."),StringLength(128,MinimumLength=8,ErrorMessage="Usa entre 8 y 128 caracteres."),DataType(DataType.Password)] public string Password {get;set;}="";
 [Required(ErrorMessage="Confirma la contraseña."),Compare(nameof(Password),ErrorMessage="Las contraseñas no coinciden."),DataType(DataType.Password)] public string Confirm {get;set;}="";
}
public class AdminForm { [Required,StringLength(450)] public string Id {get;set;}=""; [Required,RegularExpression("^(Cliente|Administrador)$")] public string Role {get;set;}=""; [Required(ErrorMessage="Selecciona el estado.")] public bool? Active {get;set;} }
