using Estoque3D.DTOs;
using Estoque3D.Models;

namespace Estoque3D.Services
{
    public interface IImpressoraServico
    {
        Task<IEnumerable<Impressora>> ListarTodos();
        Task<Impressora> BuscarPorId(int id);
        Task<Impressora> Criar(ImpressoraDTO dados);
        Task Atualizar(int id, ImpressoraDTO dados);
        Task Remover(int id);
    }
}
