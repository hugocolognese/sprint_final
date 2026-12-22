using System.ComponentModel.DataAnnotations;

namespace Estoque3D.Models
{
    public class Usuario
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(50)]
        public string NomeUsuario { get; set; } = string.Empty;

        [Required]
        public string Senha { get; set; } = string.Empty;

        [Required]
        [MaxLength(20)]
        public string Perfil { get; set; } = "Visualizador";
    }
}
