using System.ComponentModel.DataAnnotations;

namespace Estoque3D.DTOs
{
    public class MovimentacaoEstoqueDTO
    {
        [Required(ErrorMessage = "Informe o tipo de item")]
        public string TipoItem { get; set; } = string.Empty;

        [Required(ErrorMessage = "Informe o ID do item")]
        public int ItemId { get; set; }

        [Required(ErrorMessage = "Informe o tipo de movimentação")]
        public string TipoMovimentacao { get; set; } = string.Empty;

        [Range(0.01, 50000, ErrorMessage = "A quantidade deve ser maior que zero")]
        public decimal Quantidade { get; set; }

        [MaxLength(200)]
        public string Motivo { get; set; } = string.Empty;
    }
}
