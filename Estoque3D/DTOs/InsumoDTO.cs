using System.ComponentModel.DataAnnotations;

namespace Estoque3D.DTOs
{
    public class InsumoDTO
    {
        [Required(ErrorMessage = "O nome do insumo é obrigatório")]
        [MaxLength(80)]
        public string Nome { get; set; } = string.Empty;

        [Required(ErrorMessage = "A categoria é obrigatória")]
        [MaxLength(50)]
        public string Categoria { get; set; } = string.Empty;

        [Range(0, 100000, ErrorMessage = "A quantidade atual não pode ser negativa")]
        public int QuantidadeAtual { get; set; }

        [Range(0, 100000, ErrorMessage = "A quantidade mínima não pode ser negativa")]
        public int QuantidadeMinima { get; set; }

        [Range(0.01, 10000, ErrorMessage = "O custo unitário deve ser maior que zero")]
        public decimal CustoUnitario { get; set; }
    }
}
