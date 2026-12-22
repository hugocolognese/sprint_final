using Estoque3D.DTOs;
using Estoque3D.Models;
using Estoque3D.Repositories;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Estoque3D.Services
{
    public class AutenticacaoServico : IAutenticacaoServico
    {
        private readonly IUsuarioRepositorio _usuarioRepositorio;
        private readonly IConfiguracaoSistemaServico _configuracaoServico;
        private readonly IConfiguration _configuracao;
        private readonly PasswordHasher<Usuario> _criptografiaSenha = new();

        public AutenticacaoServico(
            IUsuarioRepositorio usuarioRepositorio,
            IConfiguracaoSistemaServico configuracaoServico,
            IConfiguration configuracao)
        {
            _usuarioRepositorio = usuarioRepositorio;
            _configuracaoServico = configuracaoServico;
            _configuracao = configuracao;
        }

        public async Task Registrar(RegistroUsuarioDTO dados)
        {
            var configuracao = await _configuracaoServico.ObterConfiguracao();
            var equipe = new List<Usuario>(await _usuarioRepositorio.ListarTodos());

            if (equipe.Count >= configuracao.LimiteEquipe)
            {
                throw new Exception("Limite de equipe atingido para o plano " + configuracao.PlanoAtivo + " (" + configuracao.LimiteEquipe + " pessoas)");
            }

            var existente = await _usuarioRepositorio.BuscarPorNome(dados.NomeUsuario);

            if (existente != null)
            {
                throw new Exception("Esse nome de usuário já existe");
            }

            if (dados.Perfil != "Admin" && dados.Perfil != "Operador" && dados.Perfil != "Visualizador")
            {
                throw new Exception("Perfil inválido. Use: Admin, Operador ou Visualizador");
            }

            var novoUsuario = new Usuario
            {
                NomeUsuario = dados.NomeUsuario,
                Perfil = dados.Perfil
            };

            novoUsuario.Senha = _criptografiaSenha.HashPassword(novoUsuario, dados.Senha);

            await _usuarioRepositorio.Adicionar(novoUsuario);
        }

        public async Task<string> Login(LoginDTO dados)
        {
            var usuario = await _usuarioRepositorio.BuscarPorNome(dados.NomeUsuario);

            if (usuario == null)
            {
                throw new UnauthorizedAccessException("Usuário ou senha inválidos");
            }

            var resultado = _criptografiaSenha.VerifyHashedPassword(usuario, usuario.Senha, dados.Senha);

            if (resultado == PasswordVerificationResult.Failed)
            {
                throw new UnauthorizedAccessException("Usuário ou senha inválidos");
            }

            var chaveTexto = _configuracao["Jwt:Chave"] ?? "";
            var chave = Encoding.ASCII.GetBytes(chaveTexto);

            var descricaoToken = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(new[]
                {
                    new Claim(ClaimTypes.NameIdentifier, usuario.Id.ToString()),
                    new Claim(ClaimTypes.Name, usuario.NomeUsuario),
                    new Claim(ClaimTypes.Role, usuario.Perfil)
                }),
                Expires = DateTime.UtcNow.AddHours(4),
                SigningCredentials = new SigningCredentials(
                    new SymmetricSecurityKey(chave),
                    SecurityAlgorithms.HmacSha256Signature),
                Issuer = _configuracao["Jwt:Emissor"],
                Audience = _configuracao["Jwt:Publico"]
            };

            var geradorToken = new JwtSecurityTokenHandler();
            var token = geradorToken.CreateToken(descricaoToken);

            return geradorToken.WriteToken(token);
        }

        public async Task<IEnumerable<Usuario>> ListarEquipe()
        {
            var usuarios = new List<Usuario>(await _usuarioRepositorio.ListarTodos());
            var resultado = new List<Usuario>();

            for (int i = 0; i < usuarios.Count; i++)
            {
                resultado.Add(new Usuario
                {
                    Id = usuarios[i].Id,
                    NomeUsuario = usuarios[i].NomeUsuario,
                    Perfil = usuarios[i].Perfil,
                    Senha = ""
                });
            }

            return resultado;
        }

        public async Task RemoverUsuario(int id)
        {
            var usuario = await _usuarioRepositorio.BuscarPorId(id);

            if (usuario == null)
            {
                throw new KeyNotFoundException("Usuário não encontrado");
            }

            await _usuarioRepositorio.Remover(usuario);
        }
    }
}
