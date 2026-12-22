using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Estoque3D.Models
{
    public class ProdutoEstoque
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string Nome { get; set; } = string.Empty;

        [Required]
        [MaxLength(40)]
        public string Sku { get; set; } = string.Empty;

        public int FilamentoId { get; set; }
        public Filamento? Filamento { get; set; }

        public int QuantidadeProntaEntrega { get; set; }

        public int QuantidadeMinima { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal CustoMedioUnitario { get; set; }

        [Column(TypeName = "decimal(5,2)")]
        public decimal MargemLucroPercentual { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal PrecoVenda { get; set; }

        [Required]
        [MaxLength(30)]
        public string Status { get; set; } = "Disponivel";
    }
}
