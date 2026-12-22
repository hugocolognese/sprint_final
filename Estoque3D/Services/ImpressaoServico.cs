using Estoque3D.DTOs;
using Estoque3D.Models;
using Estoque3D.Repositories;

namespace Estoque3D.Services
{
    public class ImpressaoServico : IImpressaoServico
    {
        private readonly IImpressaoRepositorio _impressaoRepositorio;
        private readonly IFilamentoRepositorio _filamentoRepositorio;
        private readonly IImpressoraRepositorio _impressoraRepositorio;
        private readonly IProdutoEstoqueRepositorio _produtoRepositorio;
        private readonly IMovimentacaoEstoqueRepositorio _movimentacaoRepositorio;
        private readonly IConfiguracaoSistemaServico _configuracaoServico;

        public ImpressaoServico(
            IImpressaoRepositorio impressaoRepositorio,
            IFilamentoRepositorio filamentoRepositorio,
            IImpressoraRepositorio impressoraRepositorio,
            IProdutoEstoqueRepositorio produtoRepositorio,
            IMovimentacaoEstoqueRepositorio movimentacaoRepositorio,
            IConfiguracaoSistemaServico configuracaoServico)
        {
            _impressaoRepositorio = impressaoRepositorio;
            _filamentoRepositorio = filamentoRepositorio;
            _impressoraRepositorio = impressoraRepositorio;
            _produtoRepositorio = produtoRepositorio;
            _movimentacaoRepositorio = movimentacaoRepositorio;
            _configuracaoServico = configuracaoServico;
        }

        private string DefinirStatusFilamento(decimal pesoAtual, decimal pesoMinimo)
        {
            if (pesoAtual <= 0)
            {
                return "Esgotado";
            }

            if (pesoAtual <= pesoMinimo)
            {
                return "Estoque Baixo";
            }

            return "Disponivel";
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

        public async Task<IEnumerable<Impressao>> ListarTodos()
        {
            return await _impressaoRepositorio.ListarTodos();
        }

        public async Task<Impressao> BuscarPorId(int id)
        {
            var impressao = await _impressaoRepositorio.BuscarPorId(id);

            if (impressao == null)
            {
                throw new KeyNotFoundException("Impressão não encontrada");
            }

            return impressao;
        }

        public async Task<Impressao> Criar(ImpressaoDTO dados)
        {
            if (dados.GramasConsumidas <= 0)
            {
                throw new Exception("As gramas consumidas devem ser maiores que zero");
            }

            if (dados.QuantidadeProduzida < 1)
            {
                throw new Exception("A quantidade produzida deve ser ao menos 1");
            }

            if (dados.TempoImpressaoHoras <= 0)
            {
                throw new Exception("O tempo de impressão deve ser maior que zero");
            }

            if (dados.Status != "Em Andamento" && dados.Status != "Concluida" && dados.Status != "Falha")
            {
                throw new Exception("Status inválido. Use: Em Andamento, Concluida ou Falha");
            }

            var filamento = await _filamentoRepositorio.BuscarPorId(dados.FilamentoId);

            if (filamento == null)
            {
                throw new Exception("Filamento informado não existe");
            }

            if (dados.GramasConsumidas > filamento.PesoAtualGramas)
            {
                throw new Exception("Saldo insuficiente na bobina. Disponível: " + filamento.PesoAtualGramas + "g");
            }

            var impressora = await _impressoraRepositorio.BuscarPorId(dados.ImpressoraId);

            if (impressora == null)
            {
                throw new Exception("Impressora informada não existe");
            }

            var configuracao = await _configuracaoServico.ObterConfiguracao();

            decimal custoMaterial = Math.Round(dados.GramasConsumidas * filamento.CustoPorGrama, 2);
            decimal custoEnergia = Math.Round((impressora.PotenciaWatts / 1000m) * dados.TempoImpressaoHoras * configuracao.TarifaEnergiaKwh, 2);
            decimal custoDepreciacao = Math.Round((impressora.ValorCompra / impressora.VidaUtilHoras) * dados.TempoImpressaoHoras, 2);
            decimal custoHoraImpressao = Math.Round(dados.TempoImpressaoHoras * configuracao.ValorHoraImpressao, 2);
            decimal custoTotal = custoMaterial + custoEnergia + custoDepreciacao + custoHoraImpressao;
            decimal precoPorHoraEfetivo = Math.Round(custoTotal / dados.TempoImpressaoHoras, 2);

            filamento.PesoAtualGramas = filamento.PesoAtualGramas - dados.GramasConsumidas;
            filamento.Status = DefinirStatusFilamento(filamento.PesoAtualGramas, filamento.PesoMinimoAlertaGramas);
            await _filamentoRepositorio.Atualizar(filamento);

            impressora.HorasTrabalhadas = impressora.HorasTrabalhadas + dados.TempoImpressaoHoras;
            await _impressoraRepositorio.Atualizar(impressora);

            if (dados.ProdutoEstoqueId != null && dados.Status == "Concluida")
            {
                var produto = await _produtoRepositorio.BuscarPorId(dados.ProdutoEstoqueId.Value);

                if (produto != null)
                {
                    produto.QuantidadeProntaEntrega = produto.QuantidadeProntaEntrega + dados.QuantidadeProduzida;
                    produto.CustoMedioUnitario = Math.Round(custoTotal / dados.QuantidadeProduzida, 2);
                    produto.Status = DefinirStatusProduto(produto.QuantidadeProntaEntrega, produto.QuantidadeMinima);
                    await _produtoRepositorio.Atualizar(produto);

                    await _movimentacaoRepositorio.Adicionar(new MovimentacaoEstoque
                    {
                        TipoItem = "Produto",
                        ItemId = produto.Id,
                        TipoMovimentacao = "Entrada",
                        Quantidade = dados.QuantidadeProduzida,
                        Motivo = "Produção concluída: " + dados.NomePeca,
                        DataMovimentacao = DateTime.Now
                    });
                }
            }

            var impressao = new Impressao
            {
                NomePeca = dados.NomePeca,
                FilamentoId = dados.FilamentoId,
                ImpressoraId = dados.ImpressoraId,
                ProdutoEstoqueId = dados.ProdutoEstoqueId,
                QuantidadeProduzida = dados.QuantidadeProduzida,
                GramasConsumidas = dados.GramasConsumidas,
                TempoImpressaoHoras = dados.TempoImpressaoHoras,
                CustoMaterial = custoMaterial,
                CustoEnergia = custoEnergia,
                CustoDepreciacao = custoDepreciacao,
                CustoHoraImpressao = custoHoraImpressao,
                CustoTotal = custoTotal,
                PrecoPorHoraEfetivo = precoPorHoraEfetivo,
                Status = dados.Status,
                DataImpressao = DateTime.Now
            };

            await _impressaoRepositorio.Adicionar(impressao);

            await _movimentacaoRepositorio.Adicionar(new MovimentacaoEstoque
            {
                TipoItem = "Filamento",
                ItemId = filamento.Id,
                TipoMovimentacao = "Saida",
                Quantidade = dados.GramasConsumidas,
                Motivo = "Impressão: " + dados.NomePeca + " (" + dados.Status + ")",
                DataMovimentacao = DateTime.Now
            });

            return impressao;
        }

        public async Task AtualizarStatus(int id, string status)
        {
            if (status != "Em Andamento" && status != "Concluida" && status != "Falha")
            {
                throw new Exception("Status inválido. Use: Em Andamento, Concluida ou Falha");
            }

            var impressao = await _impressaoRepositorio.BuscarPorId(id);

            if (impressao == null)
            {
                throw new KeyNotFoundException("Impressão não encontrada");
            }

            string statusAnterior = impressao.Status;
            impressao.Status = status;
            await _impressaoRepositorio.Atualizar(impressao);

            if (impressao.ProdutoEstoqueId != null && statusAnterior != status)
            {
                var produto = await _produtoRepositorio.BuscarPorId(impressao.ProdutoEstoqueId.Value);

                if (produto != null)
                {
                    if (statusAnterior != "Concluida" && status == "Concluida")
                    {
                        produto.QuantidadeProntaEntrega = produto.QuantidadeProntaEntrega + impressao.QuantidadeProduzida;
                        produto.CustoMedioUnitario = Math.Round(impressao.CustoTotal / impressao.QuantidadeProduzida, 2);
                        produto.Status = DefinirStatusProduto(produto.QuantidadeProntaEntrega, produto.QuantidadeMinima);
                        await _produtoRepositorio.Atualizar(produto);

                        await _movimentacaoRepositorio.Adicionar(new MovimentacaoEstoque
                        {
                            TipoItem = "Produto",
                            ItemId = produto.Id,
                            TipoMovimentacao = "Entrada",
                            Quantidade = impressao.QuantidadeProduzida,
                            Motivo = "Alteração de status da impressão: " + impressao.NomePeca,
                            DataMovimentacao = DateTime.Now
                        });
                    }
                    else if (statusAnterior == "Concluida" && status != "Concluida")
                    {
                        int novaQtd = produto.QuantidadeProntaEntrega - impressao.QuantidadeProduzida;
                        if (novaQtd < 0)
                        {
                            novaQtd = 0;
                        }

                        produto.QuantidadeProntaEntrega = novaQtd;
                        produto.Status = DefinirStatusProduto(produto.QuantidadeProntaEntrega, produto.QuantidadeMinima);
                        await _produtoRepositorio.Atualizar(produto);

                        await _movimentacaoRepositorio.Adicionar(new MovimentacaoEstoque
                        {
                            TipoItem = "Produto",
                            ItemId = produto.Id,
                            TipoMovimentacao = "Saida",
                            Quantidade = impressao.QuantidadeProduzida,
                            Motivo = "Alteração de status da impressão: " + impressao.NomePeca,
                            DataMovimentacao = DateTime.Now
                        });
                    }
                }
            }
        }

        public async Task Remover(int id)
        {
            var impressao = await _impressaoRepositorio.BuscarPorId(id);

            if (impressao == null)
            {
                throw new KeyNotFoundException("Impressão não encontrada");
            }

            var filamento = await _filamentoRepositorio.BuscarPorId(impressao.FilamentoId);

            if (filamento != null)
            {
                decimal novoPeso = filamento.PesoAtualGramas + impressao.GramasConsumidas;
                if (novoPeso > filamento.PesoInicialGramas)
                {
                    novoPeso = filamento.PesoInicialGramas;
                }

                filamento.PesoAtualGramas = novoPeso;
                filamento.Status = DefinirStatusFilamento(filamento.PesoAtualGramas, filamento.PesoMinimoAlertaGramas);
                await _filamentoRepositorio.Atualizar(filamento);

                await _movimentacaoRepositorio.Adicionar(new MovimentacaoEstoque
                {
                    TipoItem = "Filamento",
                    ItemId = filamento.Id,
                    TipoMovimentacao = "Entrada",
                    Quantidade = impressao.GramasConsumidas,
                    Motivo = "Estorno de impressão removida: " + impressao.NomePeca,
                    DataMovimentacao = DateTime.Now
                });
            }

            if (impressao.ProdutoEstoqueId != null && impressao.Status == "Concluida")
            {
                var produto = await _produtoRepositorio.BuscarPorId(impressao.ProdutoEstoqueId.Value);

                if (produto != null)
                {
                    int novaQtd = produto.QuantidadeProntaEntrega - impressao.QuantidadeProduzida;
                    if (novaQtd < 0)
                    {
                        novaQtd = 0;
                    }

                    produto.QuantidadeProntaEntrega = novaQtd;
                    produto.Status = DefinirStatusProduto(produto.QuantidadeProntaEntrega, produto.QuantidadeMinima);
                    await _produtoRepositorio.Atualizar(produto);
                }
            }

            await _impressaoRepositorio.Remover(impressao);
        }
    }
}
