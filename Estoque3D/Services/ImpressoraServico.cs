using Estoque3D.DTOs;
using Estoque3D.Models;
using Estoque3D.Repositories;

namespace Estoque3D.Services
{
    public class ImpressoraServico : IImpressoraServico
    {
        private readonly IImpressoraRepositorio _repositorio;
        private readonly IConfiguracaoSistemaServico _configuracaoServico;

        public ImpressoraServico(
            IImpressoraRepositorio repositorio,
            IConfiguracaoSistemaServico configuracaoServico)
        {
            _repositorio = repositorio;
            _configuracaoServico = configuracaoServico;
        }

        public async Task<IEnumerable<Impressora>> ListarTodos()
        {
            return await _repositorio.ListarTodos();
        }

        public async Task<Impressora> BuscarPorId(int id)
        {
            var impressora = await _repositorio.BuscarPorId(id);

            if (impressora == null)
            {
                throw new KeyNotFoundException("Impressora não encontrada");
            }

            return impressora;
        }

        public async Task<Impressora> Criar(ImpressoraDTO dados)
        {
            var configuracao = await _configuracaoServico.ObterConfiguracao();
            var lista = new List<Impressora>(await _repositorio.ListarTodos());

            if (lista.Count >= configuracao.LimiteImpressoras)
            {
                throw new Exception("Limite de impressoras atingido para o plano " + configuracao.PlanoAtivo + " (" + configuracao.LimiteImpressoras + " impressoras)");
            }

            if (dados.Status != "Livre" && dados.Status != "Imprimindo" && dados.Status != "Manutencao")
            {
                throw new Exception("Status inválido. Use: Livre, Imprimindo ou Manutencao");
            }

            var impressora = new Impressora
            {
                Nome = dados.Nome,
                Modelo = dados.Modelo,
                PotenciaWatts = dados.PotenciaWatts,
                ValorCompra = dados.ValorCompra,
                VidaUtilHoras = dados.VidaUtilHoras,
                HorasTrabalhadas = dados.HorasTrabalhadas,
                Status = dados.Status
            };

            await _repositorio.Adicionar(impressora);
            return impressora;
        }

        public async Task Atualizar(int id, ImpressoraDTO dados)
        {
            var impressora = await _repositorio.BuscarPorId(id);

            if (impressora == null)
            {
                throw new KeyNotFoundException("Impressora não encontrada");
            }

            if (dados.Status != "Livre" && dados.Status != "Imprimindo" && dados.Status != "Manutencao")
            {
                throw new Exception("Status inválido. Use: Livre, Imprimindo ou Manutencao");
            }

            impressora.Nome = dados.Nome;
            impressora.Modelo = dados.Modelo;
            impressora.PotenciaWatts = dados.PotenciaWatts;
            impressora.ValorCompra = dados.ValorCompra;
            impressora.VidaUtilHoras = dados.VidaUtilHoras;
            impressora.HorasTrabalhadas = dados.HorasTrabalhadas;
            impressora.Status = dados.Status;

            await _repositorio.Atualizar(impressora);
        }

        public async Task Remover(int id)
        {
            var impressora = await _repositorio.BuscarPorId(id);

            if (impressora == null)
            {
                throw new KeyNotFoundException("Impressora não encontrada");
            }

            await _repositorio.Remover(impressora);
        }
    }
}
