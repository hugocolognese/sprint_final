using Estoque3D.DTOs;
using Estoque3D.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Estoque3D.Controllers
{
    [Route("api/configuracao")]
    [ApiController]
    public class ConfiguracaoSistemaController : ControllerBase
    {
        private readonly IConfiguracaoSistemaServico _servico;

        public ConfiguracaoSistemaController(IConfiguracaoSistemaServico servico)
        {
            _servico = servico;
        }

        [HttpGet]
        public async Task<IActionResult> ObterConfiguracao()
        {
            var configuracao = await _servico.ObterConfiguracao();
            return Ok(configuracao);
        }

        [Authorize(Roles = "Admin")]
        [HttpPut]
        public async Task<IActionResult> Atualizar([FromBody] ConfiguracaoSistemaDTO dados)
        {
            try
            {
                var configuracao = await _servico.Atualizar(dados);
                return Ok(configuracao);
            }
            catch (Exception ex)
            {
                return BadRequest(new { erro = ex.Message });
            }
        }
    }
}
