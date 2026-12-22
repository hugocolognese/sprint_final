using Estoque3D.DTOs;
using Estoque3D.Models;
using Estoque3D.Repositories;

namespace Estoque3D.Services
{
    public class InsumoServico : IInsumoServico
    {
        private readonly IInsumoRepositorio _repositorio;
        private readonly IMovimentacaoEstoqueRepositorio _movimentacaoRepositorio;

        public InsumoServico(IInsumoRepositorio repositorio, IMovimentacaoEstoqueRepositorio movimentacaoRepositorio)
        {
            _repositorio = repositorio;
            _movimentacaoRepositorio = movimentacaoRepositorio;
        }

        private string DefinirStatus(int quantidadeAtual, int quantidadeMinima)
        {
            if (quantidadeAtual <= 0)
            {
                return "Esgotado";
            }

            if (quantidadeAtual <= quantidadeMinima)
            {
                return "Estoque Baixo";
            }

            return "Normal";
        }

        public async Task<IEnumerable<Insumo>> ListarTodos()
        {
            return await _repositorio.ListarTodos();
        }

        public async Task<IEnumerable<Insumo>> ListarAlertas()
        {
            var todos = new List<Insumo>(await _repositorio.ListarTodos());
            var alertas = new List<Insumo>();

            for (int i = 0; i < todos.Count; i++)
            {
                if (todos[i].Status == "Estoque Baixo" || todos[i].Status == "Esgotado")
                {
                    alertas.Add(todos[i]);
                }
            }

            return alertas;
        }

        public async Task<Insumo> BuscarPorId(int id)
        {
            var insumo = await _repositorio.BuscarPorId(id);

            if (insumo == null)
            {
                throw new KeyNotFoundException("Insumo não encontrado");
            }

            return insumo;
        }

        public async Task<Insumo> Criar(InsumoDTO dados)
        {
            var insumo = new Insumo
            {
                Nome = dados.Nome,
                Categoria = dados.Categoria,
                QuantidadeAtual = dados.QuantidadeAtual,
                QuantidadeMinima = dados.QuantidadeMinima,
                CustoUnitario = dados.CustoUnitario,
                Status = DefinirStatus(dados.QuantidadeAtual, dados.QuantidadeMinima)
            };

            await _repositorio.Adicionar(insumo);

            if (insumo.QuantidadeAtual > 0)
            {
                await _movimentacaoRepositorio.Adicionar(new MovimentacaoEstoque
                {
                    TipoItem = "Insumo",
                    ItemId = insumo.Id,
                    TipoMovimentacao = "Entrada",
                    Quantidade = insumo.QuantidadeAtual,
                    Motivo = "Cadastro de insumo: " + insumo.Nome,
                    DataMovimentacao = DateTime.Now
                });
            }

            return insumo;
        }

        public async Task Atualizar(int id, InsumoDTO dados)
        {
            var insumo = await _repositorio.BuscarPorId(id);

            if (insumo == null)
            {
                throw new KeyNotFoundException("Insumo não encontrado");
            }

            int quantidadeAnterior = insumo.QuantidadeAtual;

            insumo.Nome = dados.Nome;
            insumo.Categoria = dados.Categoria;
            insumo.QuantidadeAtual = dados.QuantidadeAtual;
            insumo.QuantidadeMinima = dados.QuantidadeMinima;
            insumo.CustoUnitario = dados.CustoUnitario;
            insumo.Status = DefinirStatus(dados.QuantidadeAtual, dados.QuantidadeMinima);

            await _repositorio.Atualizar(insumo);

            int diferenca = dados.QuantidadeAtual - quantidadeAnterior;

            if (diferenca > 0)
            {
                await _movimentacaoRepositorio.Adicionar(new MovimentacaoEstoque
                {
                    TipoItem = "Insumo",
                    ItemId = insumo.Id,
                    TipoMovimentacao = "Entrada",
                    Quantidade = diferenca,
                    Motivo = "Ajuste de estoque: " + insumo.Nome,
                    DataMovimentacao = DateTime.Now
                });
            }
            else if (diferenca < 0)
            {
                await _movimentacaoRepositorio.Adicionar(new MovimentacaoEstoque
                {
                    TipoItem = "Insumo",
                    ItemId = insumo.Id,
                    TipoMovimentacao = "Saida",
                    Quantidade = Math.Abs(diferenca),
                    Motivo = "Ajuste de estoque: " + insumo.Nome,
                    DataMovimentacao = DateTime.Now
                });
            }
        }

        public async Task Remover(int id)
        {
            var insumo = await _repositorio.BuscarPorId(id);

            if (insumo == null)
            {
                throw new KeyNotFoundException("Insumo não encontrado");
            }

            await _repositorio.Remover(insumo);
        }
    }
}
