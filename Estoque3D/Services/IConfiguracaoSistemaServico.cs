using Estoque3D.DTOs;
using Estoque3D.Models;

namespace Estoque3D.Services
{
    public interface IConfiguracaoSistemaServico
    {
        Task<ConfiguracaoSistema> ObterConfiguracao();
        Task<ConfiguracaoSistema> Atualizar(ConfiguracaoSistemaDTO dados);
    }
}
