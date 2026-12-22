using Estoque3D.Models;

namespace Estoque3D.Repositories
{
    public interface IFilamentoRepositorio
    {
        Task<IEnumerable<Filamento>> ListarTodos();
        Task<Filamento?> BuscarPorId(int id);
        Task Adicionar(Filamento filamento);
        Task Atualizar(Filamento filamento);
        Task Remover(Filamento filamento);
    }
}
