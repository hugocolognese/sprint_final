using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Estoque3D.Models
{
    public class Insumo
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(80)]
        public string Nome { get; set; } = string.Empty;

        [Required]
        [MaxLength(50)]
        public string Categoria { get; set; } = string.Empty;

        public int QuantidadeAtual { get; set; }

        public int QuantidadeMinima { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal CustoUnitario { get; set; }

        [Required]
        [MaxLength(30)]
        public string Status { get; set; } = "Normal";
    }
}
