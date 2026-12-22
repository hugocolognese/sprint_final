using Estoque3D.DTOs;

namespace Estoque3D.Services
{
    public interface IPrecificacaoServico
    {
        Task<object> CalcularPrecoVenda(CalculoPrecificacaoDTO dados);
    }
}
