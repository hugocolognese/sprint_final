using Estoque3D.DTOs;
using Estoque3D.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Estoque3D.Controllers
{
    [Route("api/movimentacoes")]
    [ApiController]
    public class MovimentacoesEstoqueController : ControllerBase
    {
        private readonly IMovimentacaoEstoqueServico _servico;

        public MovimentacoesEstoqueController(IMovimentacaoEstoqueServico servico)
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
        public async Task<IActionResult> RegistrarManual([FromBody] MovimentacaoEstoqueDTO dados)
        {
            try
            {
                var movimentacao = await _servico.RegistrarManual(dados);
                return StatusCode(201, movimentacao);
            }
            catch (Exception ex)
            {
                return BadRequest(new { erro = ex.Message });
            }
        }

        [Authorize(Roles = "Admin,Operador")]
        [HttpPut("{id}")]
        public async Task<IActionResult> Atualizar(int id, [FromBody] MovimentacaoEstoqueDTO dados)
        {
            try
            {
                await _servico.Atualizar(id, dados);
                return Ok(new { mensagem = "Movimentação atualizada com sucesso" });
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
        [HttpDelete("limpar")]
        public async Task<IActionResult> LimparHistorico()
        {
            await _servico.LimparHistorico();
            return Ok(new { mensagem = "Histórico de movimentações apagado com sucesso" });
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> Remover(int id)
        {
            try
            {
                await _servico.Remover(id);
                return Ok(new { mensagem = "Movimentação removida com sucesso" });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { erro = ex.Message });
            }
        }
    }
}
