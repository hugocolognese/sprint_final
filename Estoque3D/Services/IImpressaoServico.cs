using Estoque3D.DTOs;
using Estoque3D.Models;

namespace Estoque3D.Services
{
    public interface IImpressaoServico
    {
        Task<IEnumerable<Impressao>> ListarTodos();
        Task<Impressao> BuscarPorId(int id);
        Task<Impressao> Criar(ImpressaoDTO dados);
        Task AtualizarStatus(int id, string status);
        Task Remover(int id);
    }
}
