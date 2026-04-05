using Microsoft.AspNetCore.Mvc;
using SistemaVendas.Data;
using SistemaVendas.Migrations;
using SistemaVendas.Models;

namespace SistemaVendas.Controllers.Cliente
{
    [Route("Cliente/Pedidos")]
    public class PedidosController : Controller
    {
        private readonly AppDbContext _context;

        public PedidosController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet("")]
        public IActionResult Index()
        {
            var email = HttpContext.Session.GetString("UsuarioEmail");

            var usuario = _context.Usuarios
                .FirstOrDefault(u => u.Email == email);

            if (usuario == null)
                return RedirectToAction("Index", "Cliente");

            var pedidos = _context.Pedidos
                .Where(p => p.UsuarioId == usuario.Id)
                .OrderByDescending(p => p.Id)
                .ToList();

            return View(pedidos);
        }
    }
}