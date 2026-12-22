using System.ComponentModel.DataAnnotations;

namespace Estoque3D.DTOs
{
    public class ImpressoraDTO
    {
        [Required(ErrorMessage = "O nome da impressora é obrigatório")]
        [MaxLength(80)]
        public string Nome { get; set; } = string.Empty;

        [Required(ErrorMessage = "O modelo da impressora é obrigatório")]
        [MaxLength(80)]
        public string Modelo { get; set; } = string.Empty;

        [Range(1, 10000, ErrorMessage = "A potência deve ser maior que zero")]
        public decimal PotenciaWatts { get; set; }

        [Range(1, 500000, ErrorMessage = "O valor de compra deve ser maior que zero")]
        public decimal ValorCompra { get; set; }

        [Range(1, 100000, ErrorMessage = "A vida útil em horas deve ser maior que zero")]
        public decimal VidaUtilHoras { get; set; }

        [Range(0, 100000, ErrorMessage = "As horas trabalhadas não podem ser negativas")]
        public decimal HorasTrabalhadas { get; set; }

        [Required(ErrorMessage = "O status é obrigatório")]
        public string Status { get; set; } = "Livre";
    }
}
