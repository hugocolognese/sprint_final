using Estoque3D.Data;
using Estoque3D.Models;
using Microsoft.EntityFrameworkCore;

namespace Estoque3D.Repositories
{
    public class MaterialRepositorio : IMaterialRepositorio
    {
        private readonly ContextoBanco _banco;

        public MaterialRepositorio(ContextoBanco banco)
        {
            _banco = banco;
        }

        public async Task<IEnumerable<Material>> ListarTodos()
        {
            return await _banco.Materiais.ToListAsync();
        }

        public async Task<Material?> BuscarPorId(int id)
        {
            return await _banco.Materiais.FindAsync(id);
        }

        public async Task Adicionar(Material material)
        {
            await _banco.Materiais.AddAsync(material);
            await _banco.SaveChangesAsync();
        }

        public async Task Atualizar(Material material)
        {
            _banco.Materiais.Update(material);
            await _banco.SaveChangesAsync();
        }

        public async Task Remover(Material material)
        {
            _banco.Materiais.Remove(material);
            await _banco.SaveChangesAsync();
        }
    }
}
