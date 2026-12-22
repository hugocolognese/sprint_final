using Estoque3D.Data;
using Estoque3D.Models;
using Microsoft.EntityFrameworkCore;

namespace Estoque3D.Repositories
{
    public class ProdutoEstoqueRepositorio : IProdutoEstoqueRepositorio
    {
        private readonly ContextoBanco _banco;

        public ProdutoEstoqueRepositorio(ContextoBanco banco)
        {
            _banco = banco;
        }

        public async Task<IEnumerable<ProdutoEstoque>> ListarTodos()
        {
            return await _banco.ProdutosEstoque
                .Include("Filamento.Material")
                .ToListAsync();
        }

        public async Task<ProdutoEstoque?> BuscarPorId(int id)
        {
            var lista = await _banco.ProdutosEstoque
                .Include("Filamento.Material")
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

        public async Task<ProdutoEstoque?> BuscarPorSku(string sku)
        {
            var lista = await _banco.ProdutosEstoque
                .Include("Filamento.Material")
                .ToListAsync();

            for (int i = 0; i < lista.Count; i++)
            {
                if (lista[i].Sku == sku)
                {
                    return lista[i];
                }
            }

            return null;
        }

        public async Task Adicionar(ProdutoEstoque produto)
        {
            await _banco.ProdutosEstoque.AddAsync(produto);
            await _banco.SaveChangesAsync();
        }

        public async Task Atualizar(ProdutoEstoque produto)
        {
            _banco.ProdutosEstoque.Update(produto);
            await _banco.SaveChangesAsync();
        }

        public async Task Remover(ProdutoEstoque produto)
        {
            _banco.ProdutosEstoque.Remove(produto);
            await _banco.SaveChangesAsync();
        }
    }
}
