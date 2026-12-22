using Estoque3D.DTOs;
using Estoque3D.Models;
using Estoque3D.Repositories;

namespace Estoque3D.Services
{
    public class ConfiguracaoSistemaServico : IConfiguracaoSistemaServico
    {
        private readonly IConfiguracaoSistemaRepositorio _repositorio;

        public ConfiguracaoSistemaServico(IConfiguracaoSistemaRepositorio repositorio)
        {
            _repositorio = repositorio;
        }

        public async Task<ConfiguracaoSistema> ObterConfiguracao()
        {
            var configuracao = await _repositorio.Buscar();

            if (configuracao == null)
            {
                configuracao = new ConfiguracaoSistema
                {
                    NomeEmpresa = "Meu Estoque 3D",
                    PlanoAtivo = "Basico",
                    LimiteImpressoras = 3,
                    LimiteEquipe = 3,
                    TarifaEnergiaKwh = 0.85m,
                    ValorHoraImpressao = 5.00m,
                    TaxaShopeePercentual = 20.00m,
                    TaxaMercadoLivrePercentual = 16.00m
                };

                await _repositorio.Adicionar(configuracao);
            }

            return configuracao;
        }

        public async Task<ConfiguracaoSistema> Atualizar(ConfiguracaoSistemaDTO dados)
        {
            int limiteImpressoras = 3;
            int limiteEquipe = 3;

            if (dados.PlanoAtivo == "Basico")
            {
                limiteImpressoras = 3;
                limiteEquipe = 3;
            }
            else if (dados.PlanoAtivo == "Pro")
            {
                limiteImpressoras = 10;
                limiteEquipe = 10;
            }
            else if (dados.PlanoAtivo == "Farm")
            {
                limiteImpressoras = 50;
                limiteEquipe = 50;
            }
            else
            {
                throw new Exception("Plano inválido. Use: Basico, Pro ou Farm");
            }

            var configuracao = await ObterConfiguracao();

            configuracao.NomeEmpresa = dados.NomeEmpresa;
            configuracao.PlanoAtivo = dados.PlanoAtivo;
            configuracao.LimiteImpressoras = limiteImpressoras;
            configuracao.LimiteEquipe = limiteEquipe;
            configuracao.TarifaEnergiaKwh = dados.TarifaEnergiaKwh;
            configuracao.ValorHoraImpressao = dados.ValorHoraImpressao;
            configuracao.TaxaShopeePercentual = dados.TaxaShopeePercentual;
            configuracao.TaxaMercadoLivrePercentual = dados.TaxaMercadoLivrePercentual;

            await _repositorio.Atualizar(configuracao);
            return configuracao;
        }
    }
}
