using Estoque3D.Data;
using Estoque3D.Models;
using Microsoft.EntityFrameworkCore;

namespace Estoque3D.Repositories
{
    public class VendaMarketplaceRepositorio : IVendaMarketplaceRepositorio
    {
        private readonly ContextoBanco _banco;

        public VendaMarketplaceRepositorio(ContextoBanco banco)
        {
            _banco = banco;
        }

        public async Task<IEnumerable<VendaMarketplace>> ListarTodos()
        {
            return await _banco.VendasMarketplace
                .Include("ProdutoEstoque")
                .ToListAsync();
        }

        public async Task<VendaMarketplace?> BuscarPorId(int id)
        {
            var lista = await _banco.VendasMarketplace
                .Include("ProdutoEstoque")
                .ToListAsync();

            for (int i = 0; i < lista.Count; i++)
            {
                if (lista[i].Id == id)
                {
                    return lista[i];
                }
            }

            return null;
        }

        public async Task<VendaMarketplace?> BuscarPorCodigoExterno(string codigoPedidoExterno)
        {
            var lista = await _banco.VendasMarketplace.ToListAsync();

            for (int i = 0; i < lista.Count; i++)
            {
                if (lista[i].CodigoPedidoExterno == codigoPedidoExterno)
                {
                    return lista[i];
                }
            }

            return null;
        }

        public async Task Adicionar(VendaMarketplace venda)
        {
            await _banco.VendasMarketplace.AddAsync(venda);
            await _banco.SaveChangesAsync();
        }

        public async Task Atualizar(VendaMarketplace venda)
        {
            _banco.VendasMarketplace.Update(venda);
            await _banco.SaveChangesAsync();
        }

        public async Task Remover(VendaMarketplace venda)
        {
            _banco.VendasMarketplace.Remove(venda);
            await _banco.SaveChangesAsync();
        }
    }
}
