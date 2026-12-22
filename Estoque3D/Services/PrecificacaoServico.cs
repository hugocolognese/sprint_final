using Estoque3D.DTOs;
using Estoque3D.Repositories;

namespace Estoque3D.Services
{
    public class PrecificacaoServico : IPrecificacaoServico
    {
        private readonly IFilamentoRepositorio _filamentoRepositorio;
        private readonly IImpressoraRepositorio _impressoraRepositorio;
        private readonly IConfiguracaoSistemaServico _configuracaoServico;

        public PrecificacaoServico(
            IFilamentoRepositorio filamentoRepositorio,
            IImpressoraRepositorio impressoraRepositorio,
            IConfiguracaoSistemaServico configuracaoServico)
        {
            _filamentoRepositorio = filamentoRepositorio;
            _impressoraRepositorio = impressoraRepositorio;
            _configuracaoServico = configuracaoServico;
        }

        public async Task<object> CalcularPrecoVenda(CalculoPrecificacaoDTO dados)
        {
            var filamento = await _filamentoRepositorio.BuscarPorId(dados.FilamentoId);

            if (filamento == null)
            {
                throw new Exception("Filamento informado não existe");
            }

            var impressora = await _impressoraRepositorio.BuscarPorId(dados.ImpressoraId);

            if (impressora == null)
            {
                throw new Exception("Impressora informada não existe");
            }

            var configuracao = await _configuracaoServico.ObterConfiguracao();

            decimal taxaMarketplace = 0;

            if (dados.IncluirTaxaMarketplace)
            {
                if (dados.TaxaMarketplacePersonalizada != null)
                {
                    taxaMarketplace = dados.TaxaMarketplacePersonalizada.Value;
                }
                else if (dados.CanalMarketplace == "Shopee")
                {
                    taxaMarketplace = configuracao.TaxaShopeePercentual;
                }
                else if (dados.CanalMarketplace == "Mercado Livre")
                {
                    taxaMarketplace = configuracao.TaxaMercadoLivrePercentual;
                }
                else
                {
                    taxaMarketplace = 0;
                }
            }

            if (taxaMarketplace >= 100)
            {
                throw new Exception("A taxa do marketplace deve ser menor que 100%");
            }

            decimal custoMaterial = Math.Round(dados.GramasEstimadas * filamento.CustoPorGrama, 2);
            decimal custoEnergia = Math.Round((impressora.PotenciaWatts / 1000m) * dados.TempoImpressaoHoras * configuracao.TarifaEnergiaKwh, 2);
            decimal custoDepreciacao = Math.Round((impressora.ValorCompra / impressora.VidaUtilHoras) * dados.TempoImpressaoHoras, 2);
            decimal custoHoraImpressao = Math.Round(dados.TempoImpressaoHoras * configuracao.ValorHoraImpressao, 2);
            decimal custoBase = custoMaterial + custoEnergia + custoDepreciacao + custoHoraImpressao + dados.CustoEmbalagem;

            decimal lucroDesejado = Math.Round(custoBase * (dados.MargemLucroPercentual / 100m), 2);
            decimal valorLiquidoAlvo = custoBase + lucroDesejado;
            decimal precoSugerido = valorLiquidoAlvo;

            if (taxaMarketplace > 0)
            {
                precoSugerido = Math.Round(valorLiquidoAlvo / (1m - (taxaMarketplace / 100m)), 2);
            }

            decimal valorTaxa = Math.Round(precoSugerido * (taxaMarketplace / 100m), 2);
            decimal valorLiquidoRecebido = precoSugerido - valorTaxa;
            decimal lucroLiquidoPrevisto = Math.Round(valorLiquidoRecebido - custoBase, 2);
            decimal precoVendaPorHora = Math.Round(precoSugerido / dados.TempoImpressaoHoras, 2);

            return new
            {
                canal = dados.IncluirTaxaMarketplace ? dados.CanalMarketplace : "Venda Direta",
                custoMaterial = custoMaterial,
                custoEnergia = custoEnergia,
                custoDepreciacao = custoDepreciacao,
                custoHoraImpressao = custoHoraImpressao,
                custoEmbalagem = dados.CustoEmbalagem,
                custoBase = custoBase,
                margemLucroPercentual = dados.MargemLucroPercentual,
                taxaMarketplacePercentual = taxaMarketplace,
                valorTaxaMarketplace = valorTaxa,
                valorLiquidoRecebido = valorLiquidoRecebido,
                precoSugeridoVenda = precoSugerido,
                lucroLiquidoPrevisto = lucroLiquidoPrevisto,
                precoVendaPorHora = precoVendaPorHora
            };
        }
    }
}
