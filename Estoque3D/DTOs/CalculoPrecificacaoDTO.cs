using System.ComponentModel.DataAnnotations;

namespace Estoque3D.DTOs
{
    public class CalculoPrecificacaoDTO
    {
        [Required(ErrorMessage = "Informe o filamento")]
        public int FilamentoId { get; set; }

        [Required(ErrorMessage = "Informe a impressora")]
        public int ImpressoraId { get; set; }

        [Range(0.1, 50000, ErrorMessage = "As gramas devem ser maiores que zero")]
        public decimal GramasEstimadas { get; set; }

        [Range(0.01, 1000, ErrorMessage = "O tempo de impressão deve ser maior que zero")]
        public decimal TempoImpressaoHoras { get; set; }

        [Range(0, 1000, ErrorMessage = "O custo de embalagem não pode ser negativo")]
        public decimal CustoEmbalagem { get; set; }

        [Range(0, 1000, ErrorMessage = "O percentual de lucro deve estar entre 0 e 1000")]
        public decimal MargemLucroPercentual { get; set; }

        public bool IncluirTaxaMarketplace { get; set; } = false;

        public string CanalMarketplace { get; set; } = "Venda Direta";

        [Range(0, 99, ErrorMessage = "A taxa personalizada deve estar entre 0 e 99")]
        public decimal? TaxaMarketplacePersonalizada { get; set; }
    }
}
