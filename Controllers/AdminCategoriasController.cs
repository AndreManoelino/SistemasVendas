using Microsoft.AspNetCore.Mvc;
using SistemaVendas.Data;
using SistemaVendas.Models;

namespace SistemaVendas.Controllers
{
    public class AdminCategoriasController : Controller
    {
        private readonly AppDbContext _context;

        public AdminCategoriasController(AppDbContext context)
        {
            _context = context;
        }

        private bool UsuarioLogado()
        {
            return HttpContext.Session.GetString("UsuarioEmail") != null;
        }

        public IActionResult Index()
        {
            if (!UsuarioLogado())
                return RedirectToAction("Login", "Account");

            var lojaId = HttpContext.Session.GetString("LojaId");

            if (lojaId == null)
                return RedirectToAction("Index", "Cliente");

            var categorias = _context.Categorias
                .Where(c => c.LojaId == int.Parse(lojaId))
                .ToList();

            return View(categorias);
        }

        [HttpPost]
        public IActionResult Criar(string nome)
        {
            var lojaId = HttpContext.Session.GetString("LojaId");

            if (lojaId == null)
                return RedirectToAction("Index");

            var categoria = new Categoria
            {
                Nome = nome,
                LojaId = int.Parse(lojaId)
            };

            _context.Categorias.Add(categoria);
            _context.SaveChanges();

            return RedirectToAction("Index");
        }
    }
}