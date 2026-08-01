using Microsoft.AspNetCore.Mvc;
using Psicare.Web.Filters;

namespace Psicare.Web.Controllers;

/// <summary>
/// Controller base com verificação de sessão autenticada.
/// </summary>
[ServiceFilter(typeof(AuthFilter))]
public abstract class BaseController : Controller
{
    protected Guid UsuarioId => Guid.Parse(HttpContext.Session.GetString("UsuarioId")!);
    protected Guid ClinicaId => Guid.Parse(HttpContext.Session.GetString("ClinicaId")!);
    protected string UsuarioNome => HttpContext.Session.GetString("UsuarioNome") ?? "";
    protected string ClinicaNome => HttpContext.Session.GetString("ClinicaNome") ?? "";
}
