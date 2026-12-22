using Estoque3D.DTOs;
using Estoque3D.Models;
using Estoque3D.Repositories;

namespace Estoque3D.Services
{
    public class ProdutoEstoqueServico : IProdutoEstoqueServico
    {
        private readonly IProdutoEstoqueRepositorio _produtoRepositorio;
        private readonly IFilamentoRepositorio _filamentoRepositorio;
        private readonly IMovimentacaoEstoqueRepositorio _movimentacaoRepositorio;
        private readonly IImpressaoRepositorio _impressaoRepositorio;

        public ProdutoEstoqueServico(
            IProdutoEstoqueRepositorio produtoRepositorio,
            IFilamentoRepositorio filamentoRepositorio,
            IMovimentacaoEstoqueRepositorio movimentacaoRepositorio,
            IImpressaoRepositorio impressaoRepositorio)
        {
            _produtoRepositorio = produtoRepositorio;
            _filamentoRepositorio = filamentoRepositorio;
            _movimentacaoRepositorio = movimentacaoRepositorio;
            _impressaoRepositorio = impressaoRepositorio;
        }

        private string DefinirStatus(int quantidade, int minimo)
        {
            if (quantidade <= 0)
            {
                return "Esgotado";
            }

            if (quantidade <= minimo)
            {
                return "Estoque Baixo";
            }

            return "Disponivel";
        }

        public async Task<IEnumerable<ProdutoEstoque>> ListarTodos()
        {
            return await _produtoRepositorio.ListarTodos();
        }

        public async Task<ProdutoEstoque> BuscarPorId(int id)
        {
            var produto = await _produtoRepositorio.BuscarPorId(id);

            if (produto == null)
            {
                throw new KeyNotFoundException("Produto não encontrado");
            }

            return produto;
        }

        public async Task<ProdutoEstoque> Criar(ProdutoEstoqueDTO dados)
        {
            var skuExistente = await _produtoRepositorio.BuscarPorSku(dados.Sku);

            if (skuExistente != null)
            {
                throw new Exception("Já existe um produto cadastrado com esse SKU");
            }

            var filamento = await _filamentoRepositorio.BuscarPorId(dados.FilamentoId);

            if (filamento == null)
            {
                throw new Exception("Filamento padrão informado não existe");
            }

            var produto = new ProdutoEstoque
            {
                Nome = dados.Nome,
                Sku = dados.Sku,
                FilamentoId = dados.FilamentoId,
                QuantidadeProntaEntrega = dados.QuantidadeProntaEntrega,
                QuantidadeMinima = dados.QuantidadeMinima,
                CustoMedioUnitario = dados.CustoMedioUnitario,
                MargemLucroPercentual = dados.MargemLucroPercentual,
                PrecoVenda = dados.PrecoVenda,
                Status = DefinirStatus(dados.QuantidadeProntaEntrega, dados.QuantidadeMinima)
            };

            await _produtoRepositorio.Adicionar(produto);

            if (produto.QuantidadeProntaEntrega > 0)
            {
                await _movimentacaoRepositorio.Adicionar(new MovimentacaoEstoque
                {
                    TipoItem = "Produto",
                    ItemId = produto.Id,
                    TipoMovimentacao = "Entrada",
                    Quantidade = produto.QuantidadeProntaEntrega,
                    Motivo = "Cadastro de produto: " + produto.Nome,
                    DataMovimentacao = DateTime.Now
                });
            }

            return produto;
        }

        public async Task Atualizar(int id, ProdutoEstoqueDTO dados)
        {
            var produto = await _produtoRepositorio.BuscarPorId(id);

            if (produto == null)
            {
                throw new KeyNotFoundException("Produto não encontrado");
            }

            var skuExistente = await _produtoRepositorio.BuscarPorSku(dados.Sku);

            if (skuExistente != null && skuExistente.Id != id)
            {
                throw new Exception("Já existe outro produto com esse SKU");
            }

            var filamento = await _filamentoRepositorio.BuscarPorId(dados.FilamentoId);

            if (filamento == null)
            {
                throw new Exception("Filamento padrão informado não existe");
            }

            int quantidadeAnterior = produto.QuantidadeProntaEntrega;

            produto.Nome = dados.Nome;
            produto.Sku = dados.Sku;
            produto.FilamentoId = dados.FilamentoId;
            produto.QuantidadeProntaEntrega = dados.QuantidadeProntaEntrega;
            produto.QuantidadeMinima = dados.QuantidadeMinima;
            produto.CustoMedioUnitario = dados.CustoMedioUnitario;
            produto.MargemLucroPercentual = dados.MargemLucroPercentual;
            produto.PrecoVenda = dados.PrecoVenda;
            produto.Status = DefinirStatus(dados.QuantidadeProntaEntrega, dados.QuantidadeMinima);

            await _produtoRepositorio.Atualizar(produto);

            int diferenca = dados.QuantidadeProntaEntrega - quantidadeAnterior;

            if (diferenca > 0)
            {
                await _movimentacaoRepositorio.Adicionar(new MovimentacaoEstoque
                {
                    TipoItem = "Produto",
                    ItemId = produto.Id,
                    TipoMovimentacao = "Entrada",
                    Quantidade = diferenca,
                    Motivo = "Ajuste de estoque: " + produto.Nome,
                    DataMovimentacao = DateTime.Now
                });
            }
            else if (diferenca < 0)
            {
                await _movimentacaoRepositorio.Adicionar(new MovimentacaoEstoque
                {
                    TipoItem = "Produto",
                    ItemId = produto.Id,
                    TipoMovimentacao = "Saida",
                    Quantidade = Math.Abs(diferenca),
                    Motivo = "Ajuste de estoque: " + produto.Nome,
                    DataMovimentacao = DateTime.Now
                });
            }
        }

        public async Task Remover(int id)
        {
            var produto = await _produtoRepositorio.BuscarPorId(id);

            if (produto == null)
            {
                throw new KeyNotFoundException("Produto não encontrado");
            }

            var impressoes = new List<Impressao>(await _impressaoRepositorio.ListarTodos());
            for (int i = 0; i < impressoes.Count; i++)
            {
                if (impressoes[i].ProdutoEstoqueId == id)
                {
                    impressoes[i].ProdutoEstoqueId = null;
                    impressoes[i].ProdutoEstoque = null;
                    await _impressaoRepositorio.Atualizar(impressoes[i]);
                }
            }

            await _produtoRepositorio.Remover(produto);
        }
    }
}
