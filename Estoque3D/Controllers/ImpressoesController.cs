using Estoque3D.DTOs;
using Estoque3D.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Estoque3D.Controllers
{
    [Route("api/impressoes")]
    [ApiController]
    public class ImpressoesController : ControllerBase
    {
        private readonly IImpressaoServico _servico;

        public ImpressoesController(IImpressaoServico servico)
        {
            _servico = servico;
        }

        [HttpGet]
        public async Task<IActionResult> ListarTodos()
        {
            return Ok(await _servico.ListarTodos());
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> BuscarPorId(int id)
        {
            try
            {
                return Ok(await _servico.BuscarPorId(id));
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { erro = ex.Message });
            }
        }

        [Authorize(Roles = "Admin,Operador")]
        [HttpPost]
        public async Task<IActionResult> Criar([FromBody] ImpressaoDTO dados)
        {
            try
            {
                var impressao = await _servico.Criar(dados);
                return CreatedAtAction(nameof(BuscarPorId), new { id = impressao.Id }, impressao);
            }
            catch (Exception ex)
            {
                return BadRequest(new { erro = ex.Message });
            }
        }

        [Authorize(Roles = "Admin,Operador")]
        [HttpPut("{id}/status")]
        public async Task<IActionResult> AtualizarStatus(int id, [FromBody] string status)
        {
            try
            {
                await _servico.AtualizarStatus(id, status);
                return Ok(new { mensagem = "Status da impressão atualizado com sucesso" });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { erro = ex.Message });
            }
            catch (Exception ex)
            {
                return BadRequest(new { erro = ex.Message });
            }
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> Remover(int id)
        {
            try
            {
                await _servico.Remover(id);
                return Ok(new { mensagem = "Impressão removida e estoque estornado com sucesso" });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { erro = ex.Message });
            }
        }
    }
}
