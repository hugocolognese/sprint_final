using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Estoque3D.Models
{
    public class VendaMarketplace
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(40)]
        public string Canal { get; set; } = string.Empty;

        [Required]
        [MaxLength(60)]
        public string CodigoPedidoExterno { get; set; } = string.Empty;

        public int ProdutoEstoqueId { get; set; }
        public ProdutoEstoque? ProdutoEstoque { get; set; }

        public int QuantidadeVendida { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal ValorUnitario { get; set; }

        [Column(TypeName = "decimal(5,2)")]
        public decimal TaxaMarketplacePercentual { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal ValorBruto { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal ValorTaxa { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal ValorLiquido { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal LucroEstimado { get; set; }

        [Required]
        [MaxLength(30)]
        public string StatusPedido { get; set; } = "Pago";

        public DateTime DataVenda { get; set; } = DateTime.Now;
    }
}
