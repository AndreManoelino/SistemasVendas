namespace SistemaVendas.Models
{
    public abstract class Pessoa
    {
        public int Id { get; protected set; }
        public string Nome { get; protected set; }
        public string Email { get; protected set; } 

        public string Telefone { get; protected set; }

        protected Pessoa(string nome, string email, string telefone)
        {
            Nome = nome;
            Email = email;
            Telefone = telefone;
        }
        public void AtualizarTelefone(string novoTelefone)
        {
            Telefone = novoTelefone;
        }
        
    }
}