using System.ComponentModel.DataAnnotations;

namespace Estoque3D.DTOs
{
    public class ProdutoEstoqueDTO
    {
        [Required(ErrorMessage = "O nome do produto é obrigatório")]
        [MaxLength(100)]
        public string Nome { get; set; } = string.Empty;

        [Required(ErrorMessage = "O SKU é obrigatório")]
        [MaxLength(40)]
        public string Sku { get; set; } = string.Empty;

        [Required(ErrorMessage = "Informe o filamento padrão")]
        public int FilamentoId { get; set; }

        [Range(0, 100000, ErrorMessage = "A quantidade não pode ser negativa")]
        public int QuantidadeProntaEntrega { get; set; }

        [Range(0, 100000, ErrorMessage = "A quantidade mínima não pode ser negativa")]
        public int QuantidadeMinima { get; set; }

        [Range(0, 10000, ErrorMessage = "O custo médio unitário não pode ser negativo")]
        public decimal CustoMedioUnitario { get; set; }

        [Range(0, 95, ErrorMessage = "A margem de lucro deve estar entre 0 e 95")]
        public decimal MargemLucroPercentual { get; set; }

        [Range(0.01, 100000, ErrorMessage = "O preço de venda deve ser maior que zero")]
        public decimal PrecoVenda { get; set; }
    }
}
