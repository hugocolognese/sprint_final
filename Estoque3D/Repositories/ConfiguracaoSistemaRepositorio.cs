using Estoque3D.Data;
using Estoque3D.Models;
using Microsoft.EntityFrameworkCore;

namespace Estoque3D.Repositories
{
    public class ConfiguracaoSistemaRepositorio : IConfiguracaoSistemaRepositorio
    {
        private readonly ContextoBanco _banco;

        public ConfiguracaoSistemaRepositorio(ContextoBanco banco)
        {
            _banco = banco;
        }

        public async Task<ConfiguracaoSistema?> Buscar()
        {
            var lista = await _banco.ConfiguracoesSistema.ToListAsync();

            if (lista.Count > 0)
            {
                return lista[0];
            }

            return null;
        }

        public async Task Adicionar(ConfiguracaoSistema configuracao)
        {
            await _banco.ConfiguracoesSistema.AddAsync(configuracao);
            await _banco.SaveChangesAsync();
        }

        public async Task Atualizar(ConfiguracaoSistema configuracao)
        {
            _banco.ConfiguracoesSistema.Update(configuracao);
            await _banco.SaveChangesAsync();
        }
    }
}
