using System.ComponentModel.DataAnnotations;

namespace Estoque3D.DTOs
{
    public class ConfiguracaoSistemaDTO
    {
        [Required(ErrorMessage = "O nome da empresa é obrigatório")]
        [MaxLength(100)]
        public string NomeEmpresa { get; set; } = string.Empty;

        [Required(ErrorMessage = "O plano é obrigatório")]
        public string PlanoAtivo { get; set; } = "Basico";

        [Range(0.01, 100, ErrorMessage = "A tarifa de energia deve ser maior que zero")]
        public decimal TarifaEnergiaKwh { get; set; }

        [Range(0, 1000, ErrorMessage = "O valor por hora não pode ser negativo")]
        public decimal ValorHoraImpressao { get; set; }

        [Range(0, 99, ErrorMessage = "A taxa da Shopee deve estar entre 0 e 99")]
        public decimal TaxaShopeePercentual { get; set; }

        [Range(0, 99, ErrorMessage = "A taxa do Mercado Livre deve estar entre 0 e 99")]
        public decimal TaxaMercadoLivrePercentual { get; set; }
    }
}
