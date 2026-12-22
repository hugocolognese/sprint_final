using Estoque3D.Data;
using Estoque3D.Models;
using Microsoft.EntityFrameworkCore;

namespace Estoque3D.Repositories
{
    public class ImpressaoRepositorio : IImpressaoRepositorio
    {
        private readonly ContextoBanco _banco;

        public ImpressaoRepositorio(ContextoBanco banco)
        {
            _banco = banco;
        }

        public async Task<IEnumerable<Impressao>> ListarTodos()
        {
            return await _banco.Impressoes
                .Include("Filamento.Material")
                .Include("Impressora")
                .Include("ProdutoEstoque")
                .ToListAsync();
        }

        public async Task<Impressao?> BuscarPorId(int id)
        {
            var lista = await _banco.Impressoes
                .Include("Filamento.Material")
                .Include("Impressora")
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

        public async Task Adicionar(Impressao impressao)
        {
            await _banco.Impressoes.AddAsync(impressao);
            await _banco.SaveChangesAsync();
        }

        public async Task Atualizar(Impressao impressao)
        {
            _banco.Impressoes.Update(impressao);
            await _banco.SaveChangesAsync();
        }

        public async Task Remover(Impressao impressao)
        {
            _banco.Impressoes.Remove(impressao);
            await _banco.SaveChangesAsync();
        }
    }
}
