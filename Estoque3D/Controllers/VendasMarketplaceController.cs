using Estoque3D.DTOs;
using Estoque3D.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Estoque3D.Controllers
{
    [Route("api/vendas-marketplace")]
    [ApiController]
    public class VendasMarketplaceController : ControllerBase
    {
        private readonly IVendaMarketplaceServico _servico;

        public VendasMarketplaceController(IVendaMarketplaceServico servico)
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
        public async Task<IActionResult> Criar([FromBody] VendaMarketplaceDTO dados)
        {
            try
            {
                var venda = await _servico.Criar(dados);
                return CreatedAtAction(nameof(BuscarPorId), new { id = venda.Id }, venda);
            }
            catch (Exception ex)
            {
                return BadRequest(new { erro = ex.Message });
            }
        }

        [Authorize(Roles = "Admin,Operador")]
        [HttpPost("sincronizar")]
        public async Task<IActionResult> SincronizarLote([FromBody] SincronizarPedidosDTO dados)
        {
            var resultado = await _servico.SincronizarLote(dados);
            return Ok(resultado);
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> Remover(int id)
        {
            try
            {
                await _servico.Remover(id);
                return Ok(new { mensagem = "Venda removida e estoque estornado com sucesso" });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { erro = ex.Message });
            }
        }
    }
}
