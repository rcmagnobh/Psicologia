using Microsoft.AspNetCore.Mvc;

namespace Psicare.Web.Controllers;

/// <summary>
/// Redireciona a raiz para login ou dashboard.
/// </summary>
public class HomeController : Controller
{
    public IActionResult Index()
    {
        if (HttpContext.Session.GetString("UsuarioId") != null)
            return RedirectToAction("Index", "Dashboard");
        return RedirectToAction("Login", "Account");
    }
}
