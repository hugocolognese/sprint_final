using Estoque3D.DTOs;
using Estoque3D.Models;

namespace Estoque3D.Services
{
    public interface IMaterialServico
    {
        Task<IEnumerable<Material>> ListarTodos();
        Task<Material> BuscarPorId(int id);
        Task<Material> Criar(MaterialDTO dados);
        Task Atualizar(int id, MaterialDTO dados);
        Task Remover(int id);
    }
}
