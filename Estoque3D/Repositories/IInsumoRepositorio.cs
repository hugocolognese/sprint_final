using Estoque3D.Models;

namespace Estoque3D.Repositories
{
    public interface IInsumoRepositorio
    {
        Task<IEnumerable<Insumo>> ListarTodos();
        Task<Insumo?> BuscarPorId(int id);
        Task Adicionar(Insumo insumo);
        Task Atualizar(Insumo insumo);
        Task Remover(Insumo insumo);
    }
}
