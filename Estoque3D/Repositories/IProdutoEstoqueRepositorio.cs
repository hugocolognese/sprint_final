using Estoque3D.Models;

namespace Estoque3D.Repositories
{
    public interface IProdutoEstoqueRepositorio
    {
        Task<IEnumerable<ProdutoEstoque>> ListarTodos();
        Task<ProdutoEstoque?> BuscarPorId(int id);
        Task<ProdutoEstoque?> BuscarPorSku(string sku);
        Task Adicionar(ProdutoEstoque produto);
        Task Atualizar(ProdutoEstoque produto);
        Task Remover(ProdutoEstoque produto);
    }
}
