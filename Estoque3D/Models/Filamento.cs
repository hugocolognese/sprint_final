using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Estoque3D.Models
{
    public class Filamento
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(60)]
        public string Marca { get; set; } = string.Empty;

        [Required]
        [MaxLength(40)]
        public string Cor { get; set; } = string.Empty;

        [MaxLength(10)]
        public string CodigoCorHex { get; set; } = "#000000";

        public int MaterialId { get; set; }
        public Material? Material { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal PesoInicialGramas { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal PesoAtualGramas { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal PesoMinimoAlertaGramas { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal PrecoCompra { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal Frete { get; set; }

        [Column(TypeName = "decimal(10,4)")]
        public decimal CustoPorGrama { get; set; }

        [MaxLength(60)]
        public string Localizacao { get; set; } = string.Empty;

        [Required]
        [MaxLength(30)]
        public string Status { get; set; } = "Disponivel";
    }
}
