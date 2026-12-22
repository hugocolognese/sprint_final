using Estoque3D.DTOs;
using Estoque3D.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Estoque3D.Controllers
{
    [Route("api/insumos")]
    [ApiController]
    public class InsumosController : ControllerBase
    {
        private readonly IInsumoServico _servico;

        public InsumosController(IInsumoServico servico)
        {
            _servico = servico;
        }

        [HttpGet]
        public async Task<IActionResult> ListarTodos()
        {
            return Ok(await _servico.ListarTodos());
        }

        [HttpGet("alertas")]
        public async Task<IActionResult> ListarAlertas()
        {
            return Ok(await _servico.ListarAlertas());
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
        public async Task<IActionResult> Criar([FromBody] InsumoDTO dados)
        {
            try
            {
                var insumo = await _servico.Criar(dados);
                return CreatedAtAction(nameof(BuscarPorId), new { id = insumo.Id }, insumo);
            }
            catch (Exception ex)
            {
                return BadRequest(new { erro = ex.Message });
            }
        }

        [Authorize(Roles = "Admin,Operador")]
        [HttpPut("{id}")]
        public async Task<IActionResult> Atualizar(int id, [FromBody] InsumoDTO dados)
        {
            try
            {
                await _servico.Atualizar(id, dados);
                return Ok(new { mensagem = "Insumo atualizado com sucesso" });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { erro = ex.Message });
            }
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> Remover(int id)
        {
            try
            {
                await _servico.Remover(id);
                return Ok(new { mensagem = "Insumo removido com sucesso" });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { erro = ex.Message });
            }
        }
    }
}
