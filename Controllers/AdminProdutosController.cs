using System.Globalization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SistemaVendas.Data;
using SistemaVendas.Models;

namespace SistemaVendas.Controllers
{
    public class AdminProdutosController : Controller
    {
        private readonly AppDbContext _context;

        public AdminProdutosController(AppDbContext context)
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

            var produtos = _context.Produtos
                .Include(p => p.Categoria)
                .Where(p => p.LojaId == int.Parse(lojaId))
                .ToList();

            var categorias = _context.Categorias
                .Where(c => c.LojaId == int.Parse(lojaId))
                .ToList();

            ViewBag.Categorias = categorias;

            return View(produtos);
        }

        [HttpPost]
        public IActionResult Criar(
            string nome,
            string descricao,
            string preco,
            int? quantidade,
            int categoriaId,
            IFormFile? imagem)
        {
            var lojaId = HttpContext.Session.GetString("LojaId");

            if (lojaId == null)
                return RedirectToAction("Index");
            decimal precoConvertido = decimal.Parse(preco, new CultureInfo("pt-BR"));   

            string? nomeArquivo = null;

            
            if (imagem != null && imagem.Length > 0)
            {
                var pasta = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/uploads");

                if (!Directory.Exists(pasta))
                    Directory.CreateDirectory(pasta);

                nomeArquivo = Guid.NewGuid() + Path.GetExtension(imagem.FileName);

                var caminho = Path.Combine(pasta, nomeArquivo);

                using (var stream = new FileStream(caminho, FileMode.Create))
                {
                    imagem.CopyTo(stream);
                }
            }

            var produto = new Produto
            {
                Nome = nome,
                Descricao = descricao,
                Preco = precoConvertido,
                Quantidade = quantidade,
                CategoriaId = categoriaId,
                LojaId = int.Parse(lojaId),
                ImagemUrl = nomeArquivo 
            };

            _context.Produtos.Add(produto);
            _context.SaveChanges();

            return RedirectToAction("Index");
        }

        public IActionResult Excluir(int id)
        {
            var produto = _context.Produtos.Find(id);

            if (produto != null)
            {
                _context.Produtos.Remove(produto);
                _context.SaveChanges();
            }

            return RedirectToAction("Index");
        }
        public IActionResult Editar(int id)
        {
            var produto = _context.Produtos.Find(id);

            if (produto == null)
                return RedirectToAction("Index");
            
            var categorias = _context.Categorias
                .Where(c => c.LojaId == produto.LojaId)
                .ToList();
            
            ViewBag.Categorias = categorias;
            return View(produto);
        }
        [HttpPost]
        public IActionResult Editar(Produto produto)
        {
            var produtoDb = _context.Produtos.Find(produto.Id);

            if (produtoDb == null)
                return RedirectToAction("Index");

            produtoDb.Nome = produto.Nome;
            produtoDb.Descricao = produto.Descricao;
            produtoDb.Preco = produto.Preco;
            produtoDb.Quantidade = produto.Quantidade;
            produtoDb.CategoriaId = produto.CategoriaId;
            produtoDb.ImagemUrl = produto.ImagemUrl;

            _context.SaveChanges();

            return RedirectToAction("Index");
        }
    }
}