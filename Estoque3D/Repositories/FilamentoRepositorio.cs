using Estoque3D.Data;
using Estoque3D.Models;
using Microsoft.EntityFrameworkCore;

namespace Estoque3D.Repositories
{
    public class FilamentoRepositorio : IFilamentoRepositorio
    {
        private readonly ContextoBanco _banco;

        public FilamentoRepositorio(ContextoBanco banco)
        {
            _banco = banco;
        }

        public async Task<IEnumerable<Filamento>> ListarTodos()
        {
            return await _banco.Filamentos
                .Include("Material")
                .ToListAsync();
        }

        public async Task<Filamento?> BuscarPorId(int id)
        {
            var lista = await _banco.Filamentos
                .Include("Material")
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

        public async Task Adicionar(Filamento filamento)
        {
            await _banco.Filamentos.AddAsync(filamento);
            await _banco.SaveChangesAsync();
        }

        public async Task Atualizar(Filamento filamento)
        {
            _banco.Filamentos.Update(filamento);
            await _banco.SaveChangesAsync();
        }

        public async Task Remover(Filamento filamento)
        {
            _banco.Filamentos.Remove(filamento);
            await _banco.SaveChangesAsync();
        }
    }
}
