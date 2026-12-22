using Estoque3D.DTOs;
using Estoque3D.Models;

namespace Estoque3D.Services
{
    public interface IAutenticacaoServico
    {
        Task Registrar(RegistroUsuarioDTO dados);
        Task<string> Login(LoginDTO dados);
        Task<IEnumerable<Usuario>> ListarEquipe();
        Task RemoverUsuario(int id);
    }
}
