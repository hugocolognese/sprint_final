using Estoque3D.DTOs;
using Estoque3D.Models;
using Estoque3D.Repositories;

namespace Estoque3D.Services
{
    public class FilamentoServico : IFilamentoServico
    {
        private readonly IFilamentoRepositorio _filamentoRepositorio;
        private readonly IMaterialRepositorio _materialRepositorio;
        private readonly IMovimentacaoEstoqueRepositorio _movimentacaoRepositorio;

        public FilamentoServico(
            IFilamentoRepositorio filamentoRepositorio,
            IMaterialRepositorio materialRepositorio,
            IMovimentacaoEstoqueRepositorio movimentacaoRepositorio)
        {
            _filamentoRepositorio = filamentoRepositorio;
            _materialRepositorio = materialRepositorio;
            _movimentacaoRepositorio = movimentacaoRepositorio;
        }

        private string DefinirStatus(decimal pesoAtual, decimal pesoMinimo)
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

        public async Task<IEnumerable<Filamento>> ListarTodos()
        {
            return await _filamentoRepositorio.ListarTodos();
        }

        public async Task<IEnumerable<Filamento>> ListarAlertas()
        {
            var todos = new List<Filamento>(await _filamentoRepositorio.ListarTodos());
            var alertas = new List<Filamento>();

            for (int i = 0; i < todos.Count; i++)
            {
                if (todos[i].Status == "Estoque Baixo" || todos[i].Status == "Esgotado")
                {
                    alertas.Add(todos[i]);
                }
            }

            return alertas;
        }

        public async Task<Filamento> BuscarPorId(int id)
        {
            var filamento = await _filamentoRepositorio.BuscarPorId(id);

            if (filamento == null)
            {
                throw new KeyNotFoundException("Filamento não encontrado");
            }

            return filamento;
        }

        public async Task<Filamento> Criar(FilamentoDTO dados)
        {
            if (dados.PesoInicialGramas <= 0)
            {
                throw new Exception("O peso inicial deve ser maior que zero");
            }

            if (dados.PesoAtualGramas < 0)
            {
                throw new Exception("O peso atual não pode ser negativo");
            }

            if (dados.PesoAtualGramas > dados.PesoInicialGramas)
            {
                throw new Exception("O peso atual não pode ser maior que o peso inicial da bobina");
            }

            if (dados.PesoMinimoAlertaGramas < 0)
            {
                throw new Exception("O peso mínimo de alerta não pode ser negativo");
            }

            if (dados.PrecoCompra <= 0)
            {
                throw new Exception("O preço de compra deve ser maior que zero");
            }

            if (dados.Frete < 0)
            {
                throw new Exception("O frete não pode ser negativo");
            }

            var material = await _materialRepositorio.BuscarPorId(dados.MaterialId);

            if (material == null)
            {
                throw new Exception("Material informado não existe");
            }

            decimal custoPorGrama = Math.Round((dados.PrecoCompra + dados.Frete) / dados.PesoInicialGramas, 4);

            var filamento = new Filamento
            {
                Marca = dados.Marca,
                Cor = dados.Cor,
                CodigoCorHex = dados.CodigoCorHex,
                MaterialId = dados.MaterialId,
                PesoInicialGramas = dados.PesoInicialGramas,
                PesoAtualGramas = dados.PesoAtualGramas,
                PesoMinimoAlertaGramas = dados.PesoMinimoAlertaGramas,
                PrecoCompra = dados.PrecoCompra,
                Frete = dados.Frete,
                CustoPorGrama = custoPorGrama,
                Localizacao = dados.Localizacao,
                Status = DefinirStatus(dados.PesoAtualGramas, dados.PesoMinimoAlertaGramas)
            };

            await _filamentoRepositorio.Adicionar(filamento);

            if (filamento.PesoAtualGramas > 0)
            {
                await _movimentacaoRepositorio.Adicionar(new MovimentacaoEstoque
                {
                    TipoItem = "Filamento",
                    ItemId = filamento.Id,
                    TipoMovimentacao = "Entrada",
                    Quantidade = filamento.PesoAtualGramas,
                    Motivo = "Cadastro de filamento: " + filamento.Marca + " " + filamento.Cor,
                    DataMovimentacao = DateTime.Now
                });
            }

            return filamento;
        }

        public async Task Atualizar(int id, FilamentoDTO dados)
        {
            if (dados.PesoInicialGramas <= 0)
            {
                throw new Exception("O peso inicial deve ser maior que zero");
            }

            if (dados.PesoAtualGramas < 0)
            {
                throw new Exception("O peso atual não pode ser negativo");
            }

            if (dados.PesoAtualGramas > dados.PesoInicialGramas)
            {
                throw new Exception("O peso atual não pode ser maior que o peso inicial da bobina");
            }

            if (dados.PesoMinimoAlertaGramas < 0)
            {
                throw new Exception("O peso mínimo de alerta não pode ser negativo");
            }

            if (dados.PrecoCompra <= 0)
            {
                throw new Exception("O preço de compra deve ser maior que zero");
            }

            if (dados.Frete < 0)
            {
                throw new Exception("O frete não pode ser negativo");
            }

            var filamento = await _filamentoRepositorio.BuscarPorId(id);

            if (filamento == null)
            {
                throw new KeyNotFoundException("Filamento não encontrado");
            }

            var material = await _materialRepositorio.BuscarPorId(dados.MaterialId);

            if (material == null)
            {
                throw new Exception("Material informado não existe");
            }

            decimal pesoAnterior = filamento.PesoAtualGramas;

            filamento.Marca = dados.Marca;
            filamento.Cor = dados.Cor;
            filamento.CodigoCorHex = dados.CodigoCorHex;
            filamento.MaterialId = dados.MaterialId;
            filamento.PesoInicialGramas = dados.PesoInicialGramas;
            filamento.PesoAtualGramas = dados.PesoAtualGramas;
            filamento.PesoMinimoAlertaGramas = dados.PesoMinimoAlertaGramas;
            filamento.PrecoCompra = dados.PrecoCompra;
            filamento.Frete = dados.Frete;
            filamento.CustoPorGrama = Math.Round((dados.PrecoCompra + dados.Frete) / dados.PesoInicialGramas, 4);
            filamento.Localizacao = dados.Localizacao;
            filamento.Status = DefinirStatus(dados.PesoAtualGramas, dados.PesoMinimoAlertaGramas);

            await _filamentoRepositorio.Atualizar(filamento);

            decimal diferenca = dados.PesoAtualGramas - pesoAnterior;

            if (diferenca > 0)
            {
                await _movimentacaoRepositorio.Adicionar(new MovimentacaoEstoque
                {
                    TipoItem = "Filamento",
                    ItemId = filamento.Id,
                    TipoMovimentacao = "Entrada",
                    Quantidade = diferenca,
                    Motivo = "Ajuste de estoque: " + filamento.Marca + " " + filamento.Cor,
                    DataMovimentacao = DateTime.Now
                });
            }
            else if (diferenca < 0)
            {
                await _movimentacaoRepositorio.Adicionar(new MovimentacaoEstoque
                {
                    TipoItem = "Filamento",
                    ItemId = filamento.Id,
                    TipoMovimentacao = "Saida",
                    Quantidade = Math.Abs(diferenca),
                    Motivo = "Ajuste de estoque: " + filamento.Marca + " " + filamento.Cor,
                    DataMovimentacao = DateTime.Now
                });
            }
        }

        public async Task Remover(int id)
        {
            var filamento = await _filamentoRepositorio.BuscarPorId(id);

            if (filamento == null)
            {
                throw new KeyNotFoundException("Filamento não encontrado");
            }

            if (filamento.PesoAtualGramas > 0)
            {
                await _movimentacaoRepositorio.Adicionar(new MovimentacaoEstoque
                {
                    TipoItem = "Filamento",
                    ItemId = filamento.Id,
                    TipoMovimentacao = "Saida",
                    Quantidade = filamento.PesoAtualGramas,
                    Motivo = "Remoção de filamento: " + filamento.Marca + " " + filamento.Cor,
                    DataMovimentacao = DateTime.Now
                });
            }

            await _filamentoRepositorio.Remover(filamento);
        }
    }
}
