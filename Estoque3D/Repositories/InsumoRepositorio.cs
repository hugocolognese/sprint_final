using Estoque3D.Data;
using Estoque3D.Models;
using Microsoft.EntityFrameworkCore;

namespace Estoque3D.Repositories
{
    public class InsumoRepositorio : IInsumoRepositorio
    {
        private readonly ContextoBanco _banco;

        public InsumoRepositorio(ContextoBanco banco)
        {
            _banco = banco;
        }

        public async Task<IEnumerable<Insumo>> ListarTodos()
        {
            return await _banco.Insumos.ToListAsync();
        }

        public async Task<Insumo?> BuscarPorId(int id)
        {
            return await _banco.Insumos.FindAsync(id);
        }

        public async Task Adicionar(Insumo insumo)
        {
            await _banco.Insumos.AddAsync(insumo);
            await _banco.SaveChangesAsync();
        }

        public async Task Atualizar(Insumo insumo)
        {
            _banco.Insumos.Update(insumo);
            await _banco.SaveChangesAsync();
        }

        public async Task Remover(Insumo insumo)
        {
            _banco.Insumos.Remove(insumo);
            await _banco.SaveChangesAsync();
        }
    }
}
