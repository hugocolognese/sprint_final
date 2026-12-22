using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Estoque3D.Models
{
    public class Impressao
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string NomePeca { get; set; } = string.Empty;

        public int FilamentoId { get; set; }
        public Filamento? Filamento { get; set; }

        public int ImpressoraId { get; set; }
        public Impressora? Impressora { get; set; }

        public int? ProdutoEstoqueId { get; set; }
        public ProdutoEstoque? ProdutoEstoque { get; set; }

        public int QuantidadeProduzida { get; set; } = 1;

        [Column(TypeName = "decimal(10,2)")]
        public decimal GramasConsumidas { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal TempoImpressaoHoras { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal CustoMaterial { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal CustoEnergia { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal CustoDepreciacao { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal CustoHoraImpressao { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal CustoTotal { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal PrecoPorHoraEfetivo { get; set; }

        [Required]
        [MaxLength(30)]
        public string Status { get; set; } = "Concluida";

        public DateTime DataImpressao { get; set; } = DateTime.Now;
    }
}
