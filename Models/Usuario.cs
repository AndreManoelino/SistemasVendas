using BCrypt.Net;

namespace SistemaVendas.Models
{
    public class Usuario : Pessoa
    {
        public string SenhaHash { get; private set;} = string.Empty;

        public bool PrimeiroLogin { get; private set;}
        public string Tipo { get; private set;} = string.Empty;

        protected Usuario(): base("", "", "")
        {
            
        }
        public Usuario(string nome, string email, string telefone, string senha, string tipo)
            :base(nome, email, telefone)
        {

            DefinirSenha(senha);
            Tipo = tipo;
            PrimeiroLogin = true;
        }
        public void DefinirSenha(string senha)
        {
            SenhaHash = BCrypt.Net.BCrypt.HashPassword(senha);
        }
        public bool ValidarSenha(string senhaDigitada)
        {
            return BCrypt.Net.BCrypt.Verify(senhaDigitada, SenhaHash);
        }

        public void AlterarSenha( string novaSenha)
        {
            SenhaHash = BCrypt.Net.BCrypt.HashPassword(novaSenha);
            PrimeiroLogin = false;
        }
        public ICollection<Loja> Lojas { get; set;} = new List<Loja>();
    }
}