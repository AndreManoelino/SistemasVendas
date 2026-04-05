using Microsoft.AspNetCore.Mvc;
using SistemaVendas.Data;
using System.Linq;

namespace SistemaVendas.Controllers.Cliente;

[Route("Cliente/Produtos")]
public class ClienteProdutosController : Controller
{
    private readonly AppDbContext _context;

    public ClienteProdutosController(AppDbContext context)
    {
        _context = context;
    }

    private int? LojaId()
    {
        return HttpContext.Session.GetInt32("LojaId");
    }

    [HttpGet("")]
    public IActionResult Index()
    {
        var lojaId = LojaId();

        if (lojaId == null)
        {
            return Content("Loja não selecionanda!");
        }

        if (lojaId == null)
            return RedirectToAction("Index", "Cliente");

        var categorias = _context.Categorias
            .Where(c => c.LojaId == lojaId)
            .ToList();

        return View(categorias);
    }

    [HttpGet("Categoria/{id}")]
    public IActionResult Categoria(int id)
    {
        var lojaId = LojaId();

        if (lojaId == null)
            return RedirectToAction("Index", "Cliente");

        var produtos = _context.Produtos
            .Where(p => p.CategoriaId == id )
            .ToList();

        ViewBag.Categoria = _context.Categorias
            .FirstOrDefault(c => c.Id == id)?.Nome;

        return View(produtos);
    }

    [HttpGet("AdicionarCarrinho/{id}")]
    public IActionResult AdicionarCarrinho(int id)
    {
        var carrinho = HttpContext.Session.GetString("Carrinho");

        List<int> itens = new();

        if (!string.IsNullOrEmpty(carrinho))
            itens = carrinho.Split(',').Select(int.Parse).ToList();

        itens.Add(id);

        HttpContext.Session.SetString("Carrinho", string.Join(",", itens));
        

        return Redirect(Request.Headers.Referer.ToString());
        
    }
}