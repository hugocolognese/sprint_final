using Estoque3D.Models;

namespace Estoque3D.Repositories
{
    public interface IImpressaoRepositorio
    {
        Task<IEnumerable<Impressao>> ListarTodos();
        Task<Impressao?> BuscarPorId(int id);
        Task Adicionar(Impressao impressao);
        Task Atualizar(Impressao impressao);
        Task Remover(Impressao impressao);
    }
}
