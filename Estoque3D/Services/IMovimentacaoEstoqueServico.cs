using Estoque3D.DTOs;
using Estoque3D.Models;

namespace Estoque3D.Services
{
    public interface IMovimentacaoEstoqueServico
    {
        Task<IEnumerable<MovimentacaoEstoque>> ListarTodos();
        Task<MovimentacaoEstoque> BuscarPorId(int id);
        Task<MovimentacaoEstoque> RegistrarManual(MovimentacaoEstoqueDTO dados);
        Task Atualizar(int id, MovimentacaoEstoqueDTO dados);
        Task Remover(int id);
        Task LimparHistorico();
    }
}
