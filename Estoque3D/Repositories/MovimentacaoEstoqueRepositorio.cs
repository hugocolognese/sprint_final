using Estoque3D.Data;
using Estoque3D.Models;
using Microsoft.EntityFrameworkCore;

namespace Estoque3D.Repositories
{
    public class MovimentacaoEstoqueRepositorio : IMovimentacaoEstoqueRepositorio
    {
        private readonly ContextoBanco _banco;

        public MovimentacaoEstoqueRepositorio(ContextoBanco banco)
        {
            _banco = banco;
        }

        public async Task<IEnumerable<MovimentacaoEstoque>> ListarTodos()
        {
            return await _banco.MovimentacoesEstoque.ToListAsync();
        }

        public async Task<MovimentacaoEstoque?> BuscarPorId(int id)
        {
            return await _banco.MovimentacoesEstoque.FindAsync(id);
        }

        public async Task Adicionar(MovimentacaoEstoque movimentacao)
        {
            await _banco.MovimentacoesEstoque.AddAsync(movimentacao);
            await _banco.SaveChangesAsync();
        }

        public async Task Atualizar(MovimentacaoEstoque movimentacao)
        {
            _banco.MovimentacoesEstoque.Update(movimentacao);
            await _banco.SaveChangesAsync();
        }

        public async Task Remover(MovimentacaoEstoque movimentacao)
        {
            _banco.MovimentacoesEstoque.Remove(movimentacao);
            await _banco.SaveChangesAsync();
        }

        public async Task LimparTodos()
        {
            var todos = await _banco.MovimentacoesEstoque.ToListAsync();
            if (todos.Count > 0)
            {
                _banco.MovimentacoesEstoque.RemoveRange(todos);
                await _banco.SaveChangesAsync();
            }
        }
    }
}
