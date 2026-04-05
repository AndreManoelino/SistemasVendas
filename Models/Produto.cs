using System.ComponentModel.DataAnnotations;
using SistemaVendas.Models;

namespace SistemaVendas.Models
{
    public class Produto
    {
        public int Id { get; set; }
        public string Nome { get; set; } = string.Empty;
        public string? Descricao { get; set; }
        public decimal Preco { get; set; }
        public int? Quantidade { get; set; }
        public int CategoriaId { get; set; }
        public Categoria? Categoria { get; set; } = null;
        public int LojaId { get; set; }
        public Loja Loja { get; set; } = null!;
        public string? ImagemUrl { get; set; }
        
    }
}          