using Estoque3D.DTOs;
using Estoque3D.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Estoque3D.Controllers
{
    [Route("api/produtos-estoque")]
    [ApiController]
    public class ProdutosEstoqueController : ControllerBase
    {
        private readonly IProdutoEstoqueServico _servico;

        public ProdutosEstoqueController(IProdutoEstoqueServico servico)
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
        public async Task<IActionResult> Criar([FromBody] ProdutoEstoqueDTO dados)
        {
            try
            {
                var produto = await _servico.Criar(dados);
                return CreatedAtAction(nameof(BuscarPorId), new { id = produto.Id }, produto);
            }
            catch (Exception ex)
            {
                return BadRequest(new { erro = ex.Message });
            }
        }

        [Authorize(Roles = "Admin,Operador")]
        [HttpPut("{id}")]
        public async Task<IActionResult> Atualizar(int id, [FromBody] ProdutoEstoqueDTO dados)
        {
            try
            {
                await _servico.Atualizar(id, dados);
                return Ok(new { mensagem = "Produto atualizado com sucesso" });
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
                return Ok(new { mensagem = "Produto removido com sucesso" });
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
    }
}
