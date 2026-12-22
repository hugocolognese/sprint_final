using Estoque3D.Models;

namespace Estoque3D.Repositories
{
    public interface IConfiguracaoSistemaRepositorio
    {
        Task<ConfiguracaoSistema?> Buscar();
        Task Adicionar(ConfiguracaoSistema configuracao);
        Task Atualizar(ConfiguracaoSistema configuracao);
    }
}
