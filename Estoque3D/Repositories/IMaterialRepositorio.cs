using Estoque3D.Models;

namespace Estoque3D.Repositories
{
    public interface IMaterialRepositorio
    {
        Task<IEnumerable<Material>> ListarTodos();
        Task<Material?> BuscarPorId(int id);
        Task Adicionar(Material material);
        Task Atualizar(Material material);
        Task Remover(Material material);
    }
}
