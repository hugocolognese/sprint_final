using Estoque3D.Data;
using Estoque3D.Models;
using Microsoft.EntityFrameworkCore;

namespace Estoque3D.Repositories
{
    public class ImpressoraRepositorio : IImpressoraRepositorio
    {
        private readonly ContextoBanco _banco;

        public ImpressoraRepositorio(ContextoBanco banco)
        {
            _banco = banco;
        }

        public async Task<IEnumerable<Impressora>> ListarTodos()
        {
            return await _banco.Impressoras.ToListAsync();
        }

        public async Task<Impressora?> BuscarPorId(int id)
        {
            return await _banco.Impressoras.FindAsync(id);
        }

        public async Task Adicionar(Impressora impressora)
        {
            await _banco.Impressoras.AddAsync(impressora);
            await _banco.SaveChangesAsync();
        }

        public async Task Atualizar(Impressora impressora)
        {
            _banco.Impressoras.Update(impressora);
            await _banco.SaveChangesAsync();
        }

        public async Task Remover(Impressora impressora)
        {
            _banco.Impressoras.Remove(impressora);
            await _banco.SaveChangesAsync();
        }
    }
}
