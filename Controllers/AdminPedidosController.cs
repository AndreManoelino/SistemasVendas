using Microsoft.AspNetCore.Mvc;
using SistemaVendas.Data;
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace SistemaVendas.Controllers
{
    public class AdminPedidosController : Controller
    {
        private readonly AppDbContext _context;

        public AdminPedidosController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var pedidos = _context.Pedidos
                .Include(p => p.Itens)
                .Include(p => p.Usuario)
                .OrderByDescending(p => p.Data)
                .ToList();

            return View(pedidos);
        }

        public IActionResult AtualizarStatus(int id, string status)
        {
            var pedido = _context.Pedidos.FirstOrDefault(p => p.Id == id);

            if (pedido == null)
                return RedirectToAction("Index");
            
            pedido.Status = status;

            _context.SaveChanges();

            return RedirectToAction("Index");
        }

        public IActionResult Detalhes(int id)
        {
            var pedido = _context.Pedidos
                .Include(p => p.Itens)
                .Include(p => p.Usuario)
                .FirstOrDefault(p => p.Id == id);

            if (pedido == null)
                return RedirectToAction("Index");

            return View(pedido);
        }
    }
}