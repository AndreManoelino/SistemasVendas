using Microsoft.AspNetCore.Mvc;

namespace SistemaVendas.Controllers
{
    public class AdminController : Controller
    {
        private bool UsuarioLogado()
        {
            return HttpContext.Session.GetString("UsuarioEmail") != null;
        }

        private bool EhAdmin()
        {
            return HttpContext.Session.GetString("UsuarioTipo") == "admin";
        }

        public IActionResult Index()
        {
            if (!UsuarioLogado())
                return RedirectToAction("Login", "Account");

            if (!EhAdmin())
                return RedirectToAction("Index", "Admin");

            return View();
        }
    }
}