using System.ComponentModel.DataAnnotations;

namespace Estoque3D.DTOs
{
    public class MaterialDTO
    {
        [Required(ErrorMessage = "O nome do material é obrigatório")]
        [MaxLength(50)]
        public string Nome { get; set; } = string.Empty;

        [Range(0, 450, ErrorMessage = "A temperatura do bico deve estar entre 0 e 450")]
        public int TemperaturaBico { get; set; }

        [Range(0, 150, ErrorMessage = "Temperatura da mesa inválida")]
        public int TemperaturaMesa { get; set; }
    }
}
