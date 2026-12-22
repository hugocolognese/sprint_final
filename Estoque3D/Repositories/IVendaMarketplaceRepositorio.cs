using Estoque3D.Models;

namespace Estoque3D.Repositories
{
    public interface IVendaMarketplaceRepositorio
    {
        Task<IEnumerable<VendaMarketplace>> ListarTodos();
        Task<VendaMarketplace?> BuscarPorId(int id);
        Task<VendaMarketplace?> BuscarPorCodigoExterno(string codigoPedidoExterno);
        Task Adicionar(VendaMarketplace venda);
        Task Atualizar(VendaMarketplace venda);
        Task Remover(VendaMarketplace venda);
    }
}
