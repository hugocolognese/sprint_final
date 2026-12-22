using Estoque3D.DTOs;
using Estoque3D.Models;
using Estoque3D.Repositories;

namespace Estoque3D.Services
{
    public class VendaMarketplaceServico : IVendaMarketplaceServico
    {
        private readonly IVendaMarketplaceRepositorio _vendaRepositorio;
        private readonly IProdutoEstoqueRepositorio _produtoRepositorio;
        private readonly IMovimentacaoEstoqueRepositorio _movimentacaoRepositorio;
        private readonly IConfiguracaoSistemaServico _configuracaoServico;

        public VendaMarketplaceServico(
            IVendaMarketplaceRepositorio vendaRepositorio,
            IProdutoEstoqueRepositorio produtoRepositorio,
            IMovimentacaoEstoqueRepositorio movimentacaoRepositorio,
            IConfiguracaoSistemaServico configuracaoServico)
        {
            _vendaRepositorio = vendaRepositorio;
            _produtoRepositorio = produtoRepositorio;
            _movimentacaoRepositorio = movimentacaoRepositorio;
            _configuracaoServico = configuracaoServico;
        }

        private string DefinirStatusProduto(int quantidade, int minimo)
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

        public async Task<IEnumerable<VendaMarketplace>> ListarTodos()
        {
            return await _vendaRepositorio.ListarTodos();
        }

        public async Task<VendaMarketplace> BuscarPorId(int id)
        {
            var venda = await _vendaRepositorio.BuscarPorId(id);

            if (venda == null)
            {
                throw new KeyNotFoundException("Venda não encontrada");
            }

            return venda;
        }

        public async Task<VendaMarketplace> Criar(VendaMarketplaceDTO dados)
        {
            if (dados.Canal != "Shopee" && dados.Canal != "Mercado Livre" && dados.Canal != "Venda Direta")
            {
                throw new Exception("Canal inválido. Use: Shopee, Mercado Livre ou Venda Direta");
            }

            var existente = await _vendaRepositorio.BuscarPorCodigoExterno(dados.CodigoPedidoExterno);

            if (existente != null)
            {
                throw new Exception("Esse código de pedido externo já foi importado");
            }

            var produto = await _produtoRepositorio.BuscarPorId(dados.ProdutoEstoqueId);

            if (produto == null)
            {
                throw new Exception("Produto informado não existe");
            }

            if (dados.QuantidadeVendida > produto.QuantidadeProntaEntrega)
            {
                throw new Exception("Estoque a pronta entrega insuficiente. Disponível: " + produto.QuantidadeProntaEntrega);
            }

            var configuracao = await _configuracaoServico.ObterConfiguracao();

            decimal taxaPercentual = 0;

            if (dados.TaxaMarketplacePersonalizada != null)
            {
                taxaPercentual = dados.TaxaMarketplacePersonalizada.Value;
            }
            else if (dados.Canal == "Shopee")
            {
                taxaPercentual = configuracao.TaxaShopeePercentual;
            }
            else if (dados.Canal == "Mercado Livre")
            {
                taxaPercentual = configuracao.TaxaMercadoLivrePercentual;
            }

            decimal valorUnitario = dados.ValorUnitarioPersonalizado ?? produto.PrecoVenda;
            decimal valorBruto = Math.Round(valorUnitario * dados.QuantidadeVendida, 2);
            decimal valorTaxa = Math.Round(valorBruto * (taxaPercentual / 100m), 2);
            decimal valorLiquido = valorBruto - valorTaxa;
            decimal custoProdutos = Math.Round(produto.CustoMedioUnitario * dados.QuantidadeVendida, 2);
            decimal lucroEstimado = valorLiquido - custoProdutos;

            produto.QuantidadeProntaEntrega = produto.QuantidadeProntaEntrega - dados.QuantidadeVendida;
            produto.Status = DefinirStatusProduto(produto.QuantidadeProntaEntrega, produto.QuantidadeMinima);
            await _produtoRepositorio.Atualizar(produto);

            var venda = new VendaMarketplace
            {
                Canal = dados.Canal,
                CodigoPedidoExterno = dados.CodigoPedidoExterno,
                ProdutoEstoqueId = produto.Id,
                QuantidadeVendida = dados.QuantidadeVendida,
                ValorUnitario = valorUnitario,
                TaxaMarketplacePercentual = taxaPercentual,
                ValorBruto = valorBruto,
                ValorTaxa = valorTaxa,
                ValorLiquido = valorLiquido,
                LucroEstimado = lucroEstimado,
                StatusPedido = dados.StatusPedido,
                DataVenda = DateTime.Now
            };

            await _vendaRepositorio.Adicionar(venda);

            await _movimentacaoRepositorio.Adicionar(new MovimentacaoEstoque
            {
                TipoItem = "Produto",
                ItemId = produto.Id,
                TipoMovimentacao = "Saida",
                Quantidade = dados.QuantidadeVendida,
                Motivo = "Venda " + dados.Canal + " - Pedido " + dados.CodigoPedidoExterno,
                DataMovimentacao = DateTime.Now
            });

            return venda;
        }

        public async Task<object> SincronizarLote(SincronizarPedidosDTO dados)
        {
            int importados = 0;
            var erros = new List<string>();

            for (int i = 0; i < dados.Pedidos.Count; i++)
            {
                var item = dados.Pedidos[i];

                try
                {
                    var produto = await _produtoRepositorio.BuscarPorSku(item.Sku);

                    if (produto == null)
                    {
                        erros.Add("SKU não encontrado: " + item.Sku);
                        continue;
                    }

                    await Criar(new VendaMarketplaceDTO
                    {
                        Canal = item.Canal,
                        CodigoPedidoExterno = item.CodigoPedidoExterno,
                        ProdutoEstoqueId = produto.Id,
                        QuantidadeVendida = item.Quantidade,
                        StatusPedido = "Pago"
                    });

                    importados++;
                }
                catch (Exception ex)
                {
                    erros.Add("Pedido " + item.CodigoPedidoExterno + ": " + ex.Message);
                }
            }

            return new
            {
                pedidosImportados = importados,
                erros = erros
            };
        }

        public async Task Remover(int id)
        {
            var venda = await _vendaRepositorio.BuscarPorId(id);

            if (venda == null)
            {
                throw new KeyNotFoundException("Venda não encontrada");
            }

            var produto = await _produtoRepositorio.BuscarPorId(venda.ProdutoEstoqueId);

            if (produto != null)
            {
                produto.QuantidadeProntaEntrega = produto.QuantidadeProntaEntrega + venda.QuantidadeVendida;
                produto.Status = DefinirStatusProduto(produto.QuantidadeProntaEntrega, produto.QuantidadeMinima);
                await _produtoRepositorio.Atualizar(produto);

                await _movimentacaoRepositorio.Adicionar(new MovimentacaoEstoque
                {
                    TipoItem = "Produto",
                    ItemId = produto.Id,
                    TipoMovimentacao = "Entrada",
                    Quantidade = venda.QuantidadeVendida,
                    Motivo = "Estorno de venda removida: " + venda.CodigoPedidoExterno,
                    DataMovimentacao = DateTime.Now
                });
            }

            await _vendaRepositorio.Remover(venda);
        }
    }
}
