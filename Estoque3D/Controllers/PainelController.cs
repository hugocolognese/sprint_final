using Estoque3D.Services;
using Microsoft.AspNetCore.Mvc;

namespace Estoque3D.Controllers
{
    [Route("api/painel")]
    [ApiController]
    public class PainelController : ControllerBase
    {
        private readonly IPainelServico _servico;

        public PainelController(IPainelServico servico)
        {
            _servico = servico;
        }

        [HttpGet("resumo")]
        public async Task<IActionResult> ObterResumo()
        {
            return Ok(await _servico.ObterResumo());
        }
    }
}
