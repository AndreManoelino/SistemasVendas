namespace SistemaVendas.Models
{
    public class Categoria
    {
        public int Id { get; set; }
        public string Nome {get; set; } = string.Empty;
        public int LojaId { get; set; }
        public Loja Loja { get; set; } = null!;

    }
}