using Microsoft.AspNetCore.Mvc;
using SistemaVendas.Data; // 🔥 FALTAVA ISSO
using SistemaVendas.Models;
using static System.Net.WebRequestMethods;

using System.Linq;

namespace SistemaVendas.Controllers.Cliente
{
    public class ClienteController : Controller
    {
        private readonly AppDbContext _context; 
        public ClienteController(AppDbContext context)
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

            var tipo = HttpContext.Session.GetString("UsuarioTipo");

            if (tipo == "admin")
                return RedirectToAction("Index", "Admin");

            ViewBag.Lojas = _context.Lojas.ToList();

            var lojaNome = HttpContext.Session.GetString("LojaNome");

            ViewBag.LojaSelecionada = lojaNome ?? "";

            return View();
        }

        public IActionResult SelecionarLoja(int id)
        {
            var loja = _context.Lojas.FirstOrDefault(l => l.Id == id);

            if (loja != null)
            {
                HttpContext.Session.SetString("LojaId", loja.Id.ToString());
                HttpContext.Session.SetString("LojaNome", loja.Nome);
                HttpContext.Session.SetInt32("LojaId", loja.Id);

                var email = HttpContext.Session.GetString("UsuarioEmail");
                var usuario = _context.Usuarios.FirstOrDefault(u => u.Email == email);

                if (usuario != null)
                {
                    bool existe = _context.UsuarioLojas
                        .Any(x => x.UsuarioId == usuario.Id && x.LojaId == loja.Id);

                    if (!existe)
                    {
                        var vinculo = new UsuarioLoja
                        {
                            UsuarioId = usuario.Id,
                            LojaId = loja.Id
                        };

                        _context.UsuarioLojas.Add(vinculo);
                        _context.SaveChanges();
                    }
                }
            }

            return RedirectToAction("Index");
        }
    }
}