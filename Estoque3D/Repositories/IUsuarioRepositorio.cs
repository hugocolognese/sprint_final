using Estoque3D.Models;

namespace Estoque3D.Repositories
{
    public interface IUsuarioRepositorio
    {
        Task<IEnumerable<Usuario>> ListarTodos();
        Task<Usuario?> BuscarPorId(int id);
        Task<Usuario?> BuscarPorNome(string nomeUsuario);
        Task Adicionar(Usuario usuario);
        Task Remover(Usuario usuario);
    }
}
