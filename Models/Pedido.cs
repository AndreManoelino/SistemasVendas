namespace SistemaVendas.Models
{
    public class Pedido
    {
        public int Id { get; set; }
        public int UsuarioId { get; set; }
        public int LojaId { get; set; }

        public DateTime Data { get; set; } = DateTime.Now;
        public decimal Total { get; set; }
        public Usuario Usuario { get; set; } = null!;
        public string Status { get; set; } = "Pendente";
        public List<PedidoItem> Itens { get; set; } = new ();
        
    }
}