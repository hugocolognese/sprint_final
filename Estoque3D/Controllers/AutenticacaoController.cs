using Estoque3D.DTOs;
using Estoque3D.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Estoque3D.Controllers
{
    [Route("api/autenticacao")]
    [ApiController]
    public class AutenticacaoController : ControllerBase
    {
        private readonly IAutenticacaoServico _servico;

        public AutenticacaoController(IAutenticacaoServico servico)
        {
            _servico = servico;
        }

        [HttpPost("registrar")]
        public async Task<IActionResult> Registrar([FromBody] RegistroUsuarioDTO dados)
        {
            try
            {
                await _servico.Registrar(dados);
                return StatusCode(201, new { mensagem = "Usuário cadastrado com sucesso" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { erro = ex.Message });
            }
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDTO dados)
        {
            try
            {
                var token = await _servico.Login(dados);
                return Ok(new { token, usuario = dados.NomeUsuario });
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(new { erro = ex.Message });
            }
        }

        [Authorize(Roles = "Admin")]
        [HttpGet("equipe")]
        public async Task<IActionResult> ListarEquipe()
        {
            var equipe = await _servico.ListarEquipe();
            return Ok(equipe);
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("equipe/{id}")]
        public async Task<IActionResult> RemoverUsuario(int id)
        {
            try
            {
                await _servico.RemoverUsuario(id);
                return Ok(new { mensagem = "Usuário removido da equipe" });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { erro = ex.Message });
            }
        }
    }
}
