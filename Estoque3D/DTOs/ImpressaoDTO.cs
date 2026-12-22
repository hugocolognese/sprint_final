using System.ComponentModel.DataAnnotations;

namespace Estoque3D.DTOs
{
    public class ImpressaoDTO
    {
        [Required(ErrorMessage = "O nome da peça é obrigatório")]
        [MaxLength(100)]
        public string NomePeca { get; set; } = string.Empty;

        [Required(ErrorMessage = "Informe o filamento utilizado")]
        public int FilamentoId { get; set; }

        [Required(ErrorMessage = "Informe a impressora utilizada")]
        public int ImpressoraId { get; set; }

        public int? ProdutoEstoqueId { get; set; }

        [Range(1, 1000, ErrorMessage = "A quantidade produzida deve ser ao menos 1")]
        public int QuantidadeProduzida { get; set; } = 1;

        [Range(0.1, 50000, ErrorMessage = "As gramas consumidas devem ser maiores que zero")]
        public decimal GramasConsumidas { get; set; }

        [Range(0.01, 1000, ErrorMessage = "O tempo de impressão em horas deve ser maior que zero")]
        public decimal TempoImpressaoHoras { get; set; }

        [Required(ErrorMessage = "Informe o status da impressão")]
        public string Status { get; set; } = "Concluida";
    }
}
