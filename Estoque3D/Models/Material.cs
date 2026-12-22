using System.ComponentModel.DataAnnotations;

namespace Estoque3D.Models
{
    public class Material
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(50)]
        public string Nome { get; set; } = string.Empty;

        public int TemperaturaBico { get; set; }

        public int TemperaturaMesa { get; set; }
    }
}
