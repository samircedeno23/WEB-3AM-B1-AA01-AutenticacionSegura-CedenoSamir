using System.Net;
using System.Net.Mail;
using System.Text;
using Microsoft.Extensions.Configuration;
namespace Datos;
public sealed class SmtpEmailService(IConfiguration configuration)
{
    public async Task SendAsync(string to,string subject,string body)
    {
        var email=configuration["Smtp:Email"]; var password=configuration["Smtp:Password"]?.Replace(" ","");
        if(string.IsNullOrWhiteSpace(email)||string.IsNullOrWhiteSpace(password)) throw new InvalidOperationException("SMTP no configurado.");
        using var message=new MailMessage { From=new MailAddress(email,"Taller Norte | Accesos"), Subject=subject, SubjectEncoding=Encoding.UTF8, BodyEncoding=Encoding.UTF8, Body=body, IsBodyHtml=true };
        message.To.Add(to);
        using var smtp=new SmtpClient("smtp.gmail.com",587) { EnableSsl=true, UseDefaultCredentials=false, Credentials=new NetworkCredential(email,password) };
        using var timeout=new CancellationTokenSource(TimeSpan.FromSeconds(25));
        await smtp.SendMailAsync(message,timeout.Token);
    }
}
