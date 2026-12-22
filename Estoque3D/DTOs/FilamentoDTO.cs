using System.ComponentModel.DataAnnotations;

namespace Estoque3D.DTOs
{
    public class FilamentoDTO
    {
        [Required(ErrorMessage = "A marca é obrigatória")]
        [MaxLength(60)]
        public string Marca { get; set; } = string.Empty;

        [Required(ErrorMessage = "A cor é obrigatória")]
        [MaxLength(40)]
        public string Cor { get; set; } = string.Empty;

        [MaxLength(10)]
        public string CodigoCorHex { get; set; } = "#000000";

        [Required(ErrorMessage = "Informe o material")]
        public int MaterialId { get; set; }

        [Range(1, 50000, ErrorMessage = "O peso inicial deve ser maior que zero")]
        public decimal PesoInicialGramas { get; set; }

        [Range(0, 50000, ErrorMessage = "O peso atual não pode ser negativo")]
        public decimal PesoAtualGramas { get; set; }

        [Range(0, 50000, ErrorMessage = "O peso mínimo de alerta não pode ser negativo")]
        public decimal PesoMinimoAlertaGramas { get; set; }

        [Range(0.01, 10000, ErrorMessage = "O preço de compra deve ser maior que zero")]
        public decimal PrecoCompra { get; set; }

        [Range(0, 5000, ErrorMessage = "O frete não pode ser negativo")]
        public decimal Frete { get; set; }

        [MaxLength(60)]
        public string Localizacao { get; set; } = string.Empty;
    }
}
