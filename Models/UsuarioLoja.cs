namespace SistemaVendas.Models
{
    public class UsuarioLoja
    {
        public int Id { get; set; }

        
        public int UsuarioId { get; set; }
        public Usuario? Usuario { get; set; }

        
        public int LojaId { get; set; }
        public Loja? Loja { get; set; }
    }
}