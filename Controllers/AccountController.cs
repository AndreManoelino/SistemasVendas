using Microsoft.AspNetCore.Mvc;
using SistemaVendas.Data;
using SistemaVendas.Models;
using ClienteModel = SistemaVendas.Models.Cliente;
namespace SistemaVendas.Controllers
{
    public class AccountController : Controller
    {
        private readonly AppDbContext _context;

        public AccountController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(string email, string senha)
        {
            var usuario = _context.Usuarios.FirstOrDefault(u => u.Email == email);

            if (usuario == null)
            {
                ViewBag.Erro = "Usuário não encontrado";
                return View();
            }

            if (!usuario.ValidarSenha(senha))
            {
                ViewBag.Erro = "Senha inválida";
                return View();
            }

            
            if (usuario.PrimeiroLogin)
            {
                HttpContext.Session.SetString("UsuarioEmail", usuario.Email);
                return RedirectToAction("TrocarSenha");
            }

            
            HttpContext.Session.SetString("UsuarioEmail", usuario.Email);
            HttpContext.Session.SetString("UsuarioTipo", usuario.Tipo);

            
            var lojaTemp = HttpContext.Session.GetInt32("LojaTemp");

            if (lojaTemp != null)
            {
                HttpContext.Session.Remove("LojaTemp");
                return RedirectToAction("Entrar", "Loja", new { id = lojaTemp });
            }

            
            if (usuario.Tipo == "admin")
            {
                var loja = _context.Lojas.FirstOrDefault(l => l.UsuarioId == usuario.Id);

                if (loja != null)
                {
                    HttpContext.Session.SetString("LojaId", loja.Id.ToString());
                    HttpContext.Session.SetString("LojaNome", loja.Nome);
                }

                return RedirectToAction("Index", "Admin");
            }

            
            if (usuario.Tipo == "cliente")
            {
                return RedirectToAction("Index", "Cliente");
            }

            return RedirectToAction("Login");
        }
        [HttpPost]
        public IActionResult CadastrarCliente(
            string nome,
            string telefone,
            string email,
            string senha,
            string cidade,
            string bairro,
            string numeroCasa,
            string tipo,
            string? nomeLoja)
        {
            var cliente = new SistemaVendas.Models.Cliente(nome, email, telefone, cidade, bairro, numeroCasa);

            var usuario = new Usuario(nome, email, telefone, senha, tipo);

            _context.Clientes.Add(cliente);
            _context.Usuarios.Add(usuario);
            _context.SaveChanges();

            
            if (tipo == "admin" && !string.IsNullOrEmpty(nomeLoja))
            {
                var loja = new Loja
                {
                    Nome = nomeLoja,
                    UsuarioId = usuario.Id
                };

                _context.Lojas.Add(loja);
                _context.SaveChanges();

                
                var usuarioLoja = new UsuarioLoja
                {
                    UsuarioId = usuario.Id,
                    LojaId = loja.Id
                };

                _context.UsuarioLojas.Add(usuarioLoja);
                _context.SaveChanges();
            }
            // teste
        
            if (tipo == "cliente")
            {
                var lojas = _context.Lojas.ToList();

                foreach (var loja in lojas)
                {
                    var usuarioLoja = new UsuarioLoja
                    {
                        UsuarioId = usuario.Id,
                        LojaId = loja.Id
                    };

                    _context.UsuarioLojas.Add(usuarioLoja);
                }

                _context.SaveChanges();
            }

            return RedirectToAction("Login");
        }
        public IActionResult TrocarSenha()
        {
            return View();
        }

        [HttpPost]
        public IActionResult TrocarSenha(string novaSenha)
        {
            var email = HttpContext.Session.GetString("UsuarioEmail");

            var usuario = _context.Usuarios.FirstOrDefault(u => u.Email == email);

            if (usuario == null)
                return RedirectToAction("Login");

            usuario.AlterarSenha(novaSenha);

            _context.SaveChanges();

            HttpContext.Session.Clear();

            return RedirectToAction("Login");
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }
    }
}