using Estoque3D.DTOs;
using Estoque3D.Models;

namespace Estoque3D.Services
{
    public interface IInsumoServico
    {
        Task<IEnumerable<Insumo>> ListarTodos();
        Task<IEnumerable<Insumo>> ListarAlertas();
        Task<Insumo> BuscarPorId(int id);
        Task<Insumo> Criar(InsumoDTO dados);
        Task Atualizar(int id, InsumoDTO dados);
        Task Remover(int id);
    }
}
