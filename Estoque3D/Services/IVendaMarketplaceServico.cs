using Estoque3D.DTOs;
using Estoque3D.Models;

namespace Estoque3D.Services
{
    public interface IVendaMarketplaceServico
    {
        Task<IEnumerable<VendaMarketplace>> ListarTodos();
        Task<VendaMarketplace> BuscarPorId(int id);
        Task<VendaMarketplace> Criar(VendaMarketplaceDTO dados);
        Task<object> SincronizarLote(SincronizarPedidosDTO dados);
        Task Remover(int id);
    }
}
