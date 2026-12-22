using Estoque3D.DTOs;
using Estoque3D.Models;
using Estoque3D.Repositories;

namespace Estoque3D.Services
{
    public class MovimentacaoEstoqueServico : IMovimentacaoEstoqueServico
    {
        private readonly IMovimentacaoEstoqueRepositorio _repositorio;

        public MovimentacaoEstoqueServico(IMovimentacaoEstoqueRepositorio repositorio)
        {
            _repositorio = repositorio;
        }

        public async Task<IEnumerable<MovimentacaoEstoque>> ListarTodos()
        {
            return await _repositorio.ListarTodos();
        }

        public async Task<MovimentacaoEstoque> BuscarPorId(int id)
        {
            var movimentacao = await _repositorio.BuscarPorId(id);

            if (movimentacao == null)
            {
                throw new KeyNotFoundException("Movimentação não encontrada");
            }

            return movimentacao;
        }

        public async Task<MovimentacaoEstoque> RegistrarManual(MovimentacaoEstoqueDTO dados)
        {
            if (dados.TipoMovimentacao != "Entrada" && dados.TipoMovimentacao != "Saida")
            {
                throw new Exception("Tipo de movimentação inválido. Use: Entrada ou Saida");
            }

            var movimentacao = new MovimentacaoEstoque
            {
                TipoItem = dados.TipoItem,
                ItemId = dados.ItemId,
                TipoMovimentacao = dados.TipoMovimentacao,
                Quantidade = dados.Quantidade,
                Motivo = dados.Motivo,
                DataMovimentacao = DateTime.Now
            };

            await _repositorio.Adicionar(movimentacao);
            return movimentacao;
        }

        public async Task Atualizar(int id, MovimentacaoEstoqueDTO dados)
        {
            if (dados.TipoMovimentacao != "Entrada" && dados.TipoMovimentacao != "Saida")
            {
                throw new Exception("Tipo de movimentação inválido. Use: Entrada ou Saida");
            }

            if (dados.TipoItem != "Filamento" && dados.TipoItem != "Produto" && dados.TipoItem != "Insumo")
            {
                throw new Exception("Tipo de item inválido. Use: Filamento, Produto ou Insumo");
            }

            if (dados.Quantidade <= 0)
            {
                throw new Exception("A quantidade deve ser maior que zero");
            }

            var movimentacao = await _repositorio.BuscarPorId(id);

            if (movimentacao == null)
            {
                throw new KeyNotFoundException("Movimentação não encontrada");
            }

            movimentacao.TipoItem = dados.TipoItem;
            movimentacao.ItemId = dados.ItemId;
            movimentacao.TipoMovimentacao = dados.TipoMovimentacao;
            movimentacao.Quantidade = dados.Quantidade;
            movimentacao.Motivo = dados.Motivo;

            await _repositorio.Atualizar(movimentacao);
        }

        public async Task Remover(int id)
        {
            var movimentacao = await _repositorio.BuscarPorId(id);

            if (movimentacao == null)
            {
                throw new KeyNotFoundException("Movimentação não encontrada");
            }

            await _repositorio.Remover(movimentacao);
        }

        public async Task LimparHistorico()
        {
            await _repositorio.LimparTodos();
        }
    }
}
