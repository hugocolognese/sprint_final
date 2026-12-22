using Estoque3D.DTOs;
using Estoque3D.Services;
using Microsoft.AspNetCore.Mvc;

namespace Estoque3D.Controllers
{
    [Route("api/precificacao")]
    [ApiController]
    public class PrecificacaoController : ControllerBase
    {
        private readonly IPrecificacaoServico _servico;

        public PrecificacaoController(IPrecificacaoServico servico)
        {
            _servico = servico;
        }

        [HttpPost("calcular")]
        public async Task<IActionResult> CalcularPrecoVenda([FromBody] CalculoPrecificacaoDTO dados)
        {
            try
            {
                var resultado = await _servico.CalcularPrecoVenda(dados);
                return Ok(resultado);
            }
            catch (Exception ex)
            {
                return BadRequest(new { erro = ex.Message });
            }
        }
    }
}
