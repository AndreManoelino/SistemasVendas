using Microsoft.AspNetCore.Mvc;
using SistemaVendas.Data;
using SistemaVendas.Models;
using static System.Net.WebRequestMethods;
using System.Linq;

namespace SistemaVendas.Controllers.Cliente
{
    public class CarrinhoController : Controller
    {
        private readonly AppDbContext _context;

        public CarrinhoController(AppDbContext context)
        {
            _context = context;
        }

        private List<int> ObterCarrinho()
        {
            var carrinho = HttpContext.Session.GetString("Carrinho");

            if (string.IsNullOrEmpty(carrinho))
                return new List<int>();

            return carrinho.Split(',').Select(int.Parse).ToList();
        }

        
        public IActionResult Index()
        {
            var itens = ObterCarrinho();

            var produtos = itens
                .Select(id => _context.Produtos.FirstOrDefault(p => p.Id == id))
                .Where(p => p != null)
                .ToList();

            return View(produtos);
        }
        

        public IActionResult Remover(int id)
        {
            var itens = ObterCarrinho();

            itens.Remove(id);

            HttpContext.Session.SetString("Carrinho", string.Join(",", itens));

            return RedirectToAction("Index");
        }

        
        public IActionResult Finalizar()
        {
            var itens = ObterCarrinho();

            if (!itens.Any())
                return RedirectToAction("Index");

            var lojaId = HttpContext.Session.GetInt32("LojaId");
            var email = HttpContext.Session.GetString("UsuarioEmail");

            var usuario = _context.Usuarios.FirstOrDefault(u => u.Email == email);

            if (usuario == null || lojaId == null)
                return RedirectToAction("Index");

            var produtos = itens
                .Select(id => _context.Produtos.FirstOrDefault(p => p.Id == id))
                .Where(p => p != null)
                .Select(p => p!)
                .ToList();

            decimal total = produtos.Sum(p => p.Preco);

            var pedido = new Pedido
            {
                UsuarioId = usuario.Id,
                LojaId = lojaId.Value,
                Total = total,
                Status = "Pendente",
                Itens = produtos
                    .GroupBy(p => p.Id)
                    .Select(g =>
                    {
                        var produto = g.First();    
                        return new PedidoItem{
                            ProdutoId = g.Key,
                            NomeProduto = g.First().Nome,
                            Preco = g.First().Preco,
                            Quantidade = g.Count()
                        };
                    }).ToList()
            };

            _context.Pedidos.Add(pedido);
            _context.SaveChanges();

            HttpContext.Session.Remove("Carrinho");

            TempData["Sucesso"] = "Pedido realizado com sucesso!";

            return RedirectToAction("Index");
        }
    }
}