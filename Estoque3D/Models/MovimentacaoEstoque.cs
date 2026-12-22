using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Estoque3D.Models
{
    public class MovimentacaoEstoque
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(30)]
        public string TipoItem { get; set; } = string.Empty;

        public int ItemId { get; set; }

        [Required]
        [MaxLength(20)]
        public string TipoMovimentacao { get; set; } = string.Empty;

        [Column(TypeName = "decimal(10,2)")]
        public decimal Quantidade { get; set; }

        [MaxLength(200)]
        public string Motivo { get; set; } = string.Empty;

        public DateTime DataMovimentacao { get; set; } = DateTime.Now;
    }
}
