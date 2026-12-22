using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Estoque3D.Models
{
    public class Impressora
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(80)]
        public string Nome { get; set; } = string.Empty;

        [Required]
        [MaxLength(80)]
        public string Modelo { get; set; } = string.Empty;

        [Column(TypeName = "decimal(10,2)")]
        public decimal PotenciaWatts { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal ValorCompra { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal VidaUtilHoras { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal HorasTrabalhadas { get; set; }

        [Required]
        [MaxLength(30)]
        public string Status { get; set; } = "Livre";
    }
}
