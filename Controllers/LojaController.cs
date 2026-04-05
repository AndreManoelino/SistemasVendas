using Microsoft.AspNetCore.Mvc;
using SistemaVendas.Data;
using SistemaVendas.Models;
using static System.Net.WebRequestMethods;

namespace SistemaVendas.Controllers
{
    public class LojaController : Controller
    {
        private readonly AppDbContext _context;

        public LojaController(AppDbContext context)
        {
            _context = context;
        }
        public IActionResult Entrar(int id)
        {
            var loja = _context.Lojas.FirstOrDefault(l => l.Id == id);
            if (loja == null)
                return RedirectToAction("Index", "Home");

            // criando verificação se o usuário está logado
            var email = HttpContext.Session.GetString("UsuarioEmail");

            if (email == null)
            {
                HttpContext.Session.SetInt32("LojaTemp", id);
                return RedirectToAction("Login", "Account");
            }

            var usuario = _context.Usuarios.FirstOrDefault(u => u.Email == email);

            if (usuario == null)
                return RedirectToAction("Login", "Account");

            var existe = _context.UsuarioLojas
                .FirstOrDefault(ul => ul.UsuarioId == usuario.Id && ul.LojaId == id);
            
            if (existe == null)
            {
                var usuarioLoja = new UsuarioLoja
                {
                    UsuarioId = usuario.Id,
                    LojaId = id
                };
                _context.UsuarioLojas.Add(usuarioLoja);
                _context.SaveChanges();
            }
            HttpContext.Session.SetInt32("LojaId", id);
            return RedirectToAction("Index", "Home");
        }
        
    }
}