namespace SistemaVendas.Models
{
    public class PedidoItem
    {
        public int Id { get; set; }
        public Pedido Pedido { get; set; } = null!;

        public int ProdutoId { get; set; }
        public string NomeProduto { get; set; } = string.Empty;
        public decimal Preco { get; set; }
        public int Quantidade { get; set; }
    }
    
}