using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Core.Infrastructure;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.ViewFeatures;

namespace Presentacion;

// Conserva la validación CSRF. Una petición inválida jamás ejecuta la acción POST.
public sealed class FormSecurityResultFilter : IAlwaysRunResultFilter
{
    public void OnResultExecuting(ResultExecutingContext context)
    {
        if(context.Result is not IAntiforgeryValidationFailedResult) return;
        var logger=context.HttpContext.RequestServices.GetRequiredService<ILogger<FormSecurityResultFilter>>();
        logger.LogWarning("Formulario rechazado por antiforgery: {Controller}/{Action}. Recargue la página.",
            context.RouteData.Values["controller"],context.RouteData.Values["action"]);
        context.Result=new ViewResult {
            ViewName="~/Views/Account/FormExpired.cshtml", StatusCode=400,
            ViewData=new ViewDataDictionary(new EmptyModelMetadataProvider(),context.ModelState)
        };
    }
    public void OnResultExecuted(ResultExecutedContext context) { }
}
