using Estoque3D.DTOs;
using Estoque3D.Models;

namespace Estoque3D.Services
{
    public interface IFilamentoServico
    {
        Task<IEnumerable<Filamento>> ListarTodos();
        Task<IEnumerable<Filamento>> ListarAlertas();
        Task<Filamento> BuscarPorId(int id);
        Task<Filamento> Criar(FilamentoDTO dados);
        Task Atualizar(int id, FilamentoDTO dados);
        Task Remover(int id);
    }
}
