using Estoque3D.DTOs;
using Estoque3D.Models;

namespace Estoque3D.Services
{
    public interface IProdutoEstoqueServico
    {
        Task<IEnumerable<ProdutoEstoque>> ListarTodos();
        Task<ProdutoEstoque> BuscarPorId(int id);
        Task<ProdutoEstoque> Criar(ProdutoEstoqueDTO dados);
        Task Atualizar(int id, ProdutoEstoqueDTO dados);
        Task Remover(int id);
    }
}
