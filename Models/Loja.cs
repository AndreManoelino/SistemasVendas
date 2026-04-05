namespace SistemaVendas.Models
{
    public class Loja
    {
        public int Id { get; private set;}
        public string Nome { get; set; } = string.Empty;
        public int UsuarioId { get; set;}
        public Usuario Usuario { get; set;} = null!;
    }
}