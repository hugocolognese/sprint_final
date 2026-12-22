using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Estoque3D.Models
{
    public class ConfiguracaoSistema
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string NomeEmpresa { get; set; } = "Meu Estoque 3D";

        [Required]
        [MaxLength(30)]
        public string PlanoAtivo { get; set; } = "Basico";

        public int LimiteImpressoras { get; set; } = 3;

        public int LimiteEquipe { get; set; } = 3;

        [Column(TypeName = "decimal(10,4)")]
        public decimal TarifaEnergiaKwh { get; set; } = 0.85m;

        [Column(TypeName = "decimal(10,2)")]
        public decimal ValorHoraImpressao { get; set; } = 5.00m;

        [Column(TypeName = "decimal(5,2)")]
        public decimal TaxaShopeePercentual { get; set; } = 20.00m;

        [Column(TypeName = "decimal(5,2)")]
        public decimal TaxaMercadoLivrePercentual { get; set; } = 16.00m;
    }
}
