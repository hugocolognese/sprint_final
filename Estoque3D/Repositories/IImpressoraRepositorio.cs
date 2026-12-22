using Estoque3D.Models;

namespace Estoque3D.Repositories
{
    public interface IImpressoraRepositorio
    {
        Task<IEnumerable<Impressora>> ListarTodos();
        Task<Impressora?> BuscarPorId(int id);
        Task Adicionar(Impressora impressora);
        Task Atualizar(Impressora impressora);
        Task Remover(Impressora impressora);
    }
}
