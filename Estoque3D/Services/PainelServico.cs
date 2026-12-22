using Estoque3D.Models;
using Estoque3D.Repositories;

namespace Estoque3D.Services
{
    public class PainelServico : IPainelServico
    {
        private readonly IConfiguracaoSistemaServico _configuracaoServico;
        private readonly IUsuarioRepositorio _usuarioRepositorio;
        private readonly IImpressoraRepositorio _impressoraRepositorio;
        private readonly IFilamentoRepositorio _filamentoRepositorio;
        private readonly IInsumoRepositorio _insumoRepositorio;
        private readonly IProdutoEstoqueRepositorio _produtoRepositorio;
        private readonly IImpressaoRepositorio _impressaoRepositorio;
        private readonly IVendaMarketplaceRepositorio _vendaRepositorio;

        public PainelServico(
            IConfiguracaoSistemaServico configuracaoServico,
            IUsuarioRepositorio usuarioRepositorio,
            IImpressoraRepositorio impressoraRepositorio,
            IFilamentoRepositorio filamentoRepositorio,
            IInsumoRepositorio insumoRepositorio,
            IProdutoEstoqueRepositorio produtoRepositorio,
            IImpressaoRepositorio impressaoRepositorio,
            IVendaMarketplaceRepositorio vendaRepositorio)
        {
            _configuracaoServico = configuracaoServico;
            _usuarioRepositorio = usuarioRepositorio;
            _impressoraRepositorio = impressoraRepositorio;
            _filamentoRepositorio = filamentoRepositorio;
            _insumoRepositorio = insumoRepositorio;
            _produtoRepositorio = produtoRepositorio;
            _impressaoRepositorio = impressaoRepositorio;
            _vendaRepositorio = vendaRepositorio;
        }

        public async Task<object> ObterResumo()
        {
            var config = await _configuracaoServico.ObterConfiguracao();
            var equipe = new List<Usuario>(await _usuarioRepositorio.ListarTodos());
            var impressoras = new List<Impressora>(await _impressoraRepositorio.ListarTodos());
            var filamentos = new List<Filamento>(await _filamentoRepositorio.ListarTodos());
            var insumos = new List<Insumo>(await _insumoRepositorio.ListarTodos());
            var produtos = new List<ProdutoEstoque>(await _produtoRepositorio.ListarTodos());
            var impressoes = new List<Impressao>(await _impressaoRepositorio.ListarTodos());
            var vendas = new List<VendaMarketplace>(await _vendaRepositorio.ListarTodos());

            decimal totalGramasFilamento = 0;
            decimal valorEstoqueFilamento = 0;
            int alertasFilamento = 0;

            for (int i = 0; i < filamentos.Count; i++)
            {
                totalGramasFilamento += filamentos[i].PesoAtualGramas;
                valorEstoqueFilamento += filamentos[i].PesoAtualGramas * filamentos[i].CustoPorGrama;

                if (filamentos[i].Status == "Estoque Baixo" || filamentos[i].Status == "Esgotado")
                {
                    alertasFilamento++;
                }
            }

            int alertasInsumo = 0;

            for (int i = 0; i < insumos.Count; i++)
            {
                if (insumos[i].Status == "Estoque Baixo" || insumos[i].Status == "Esgotado")
                {
                    alertasInsumo++;
                }
            }

            int totalPecasProntaEntrega = 0;
            int alertasProduto = 0;

            for (int i = 0; i < produtos.Count; i++)
            {
                totalPecasProntaEntrega += produtos[i].QuantidadeProntaEntrega;

                if (produtos[i].Status == "Estoque Baixo" || produtos[i].Status == "Esgotado")
                {
                    alertasProduto++;
                }
            }

            decimal faturamentoBruto = 0;
            decimal faturamentoLiquido = 0;
            decimal lucroEstimado = 0;

            for (int i = 0; i < vendas.Count; i++)
            {
                faturamentoBruto += vendas[i].ValorBruto;
                faturamentoLiquido += vendas[i].ValorLiquido;
                lucroEstimado += vendas[i].LucroEstimado;
            }

            return new
            {
                NomeEmpresa = config.NomeEmpresa,
                planoAtivo = config.PlanoAtivo,
                impressorasUsadas = impressoras.Count,
                limiteImpressoras = config.LimiteImpressoras,
                equipeUsada = equipe.Count,
                limiteEquipe = config.LimiteEquipe,
                totalBobinas = filamentos.Count,
                totalGramasFilamento = Math.Round(totalGramasFilamento, 2),
                valorEstoqueFilamento = Math.Round(valorEstoqueFilamento, 2),
                alertasFilamento = alertasFilamento,
                alertasInsumo = alertasInsumo,
                alertasProduto = alertasProduto,
                totalPecasProntaEntrega = totalPecasProntaEntrega,
                totalImpressoes = impressoes.Count,
                totalVendas = vendas.Count,
                faturamentoBruto = Math.Round(faturamentoBruto, 2),
                faturamentoLiquido = Math.Round(faturamentoLiquido, 2),
                lucroEstimado = Math.Round(lucroEstimado, 2)
            };
        }
    }
}
