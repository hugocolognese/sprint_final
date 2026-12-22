using Estoque3D.Models;

namespace Estoque3D.Repositories
{
    public interface IMovimentacaoEstoqueRepositorio
    {
        Task<IEnumerable<MovimentacaoEstoque>> ListarTodos();
        Task<MovimentacaoEstoque?> BuscarPorId(int id);
        Task Adicionar(MovimentacaoEstoque movimentacao);
        Task Atualizar(MovimentacaoEstoque movimentacao);
        Task Remover(MovimentacaoEstoque movimentacao);
        Task LimparTodos();
    }
}
