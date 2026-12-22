using System.ComponentModel.DataAnnotations;

namespace Estoque3D.DTOs
{
    public class RegistroUsuarioDTO
    {
        [Required(ErrorMessage = "O nome de usuário é obrigatório")]
        [StringLength(50, MinimumLength = 3, ErrorMessage = "O nome de usuário deve ter entre 3 e 50 caracteres")]
        public string NomeUsuario { get; set; } = string.Empty;

        [Required(ErrorMessage = "A senha é obrigatória")]
        [StringLength(50, MinimumLength = 4, ErrorMessage = "A senha deve ter no mínimo 4 caracteres")]
        public string Senha { get; set; } = string.Empty;

        [Required(ErrorMessage = "O perfil é obrigatório")]
        public string Perfil { get; set; } = "Visualizador";
    }
}
