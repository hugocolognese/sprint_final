using Estoque3D.Data;
using Estoque3D.Models;
using Microsoft.EntityFrameworkCore;

namespace Estoque3D.Repositories
{
    public class UsuarioRepositorio : IUsuarioRepositorio
    {
        private readonly ContextoBanco _banco;

        public UsuarioRepositorio(ContextoBanco banco)
        {
            _banco = banco;
        }

        public async Task<IEnumerable<Usuario>> ListarTodos()
        {
            return await _banco.Usuarios.ToListAsync();
        }

        public async Task<Usuario?> BuscarPorId(int id)
        {
            return await _banco.Usuarios.FindAsync(id);
        }

        public async Task<Usuario?> BuscarPorNome(string nomeUsuario)
        {
            var usuarios = await _banco.Usuarios.ToListAsync();

            for (int i = 0; i < usuarios.Count; i++)
            {
                if (usuarios[i].NomeUsuario == nomeUsuario)
                {
                    return usuarios[i];
                }
            }

            return null;
        }

        public async Task Adicionar(Usuario usuario)
        {
            await _banco.Usuarios.AddAsync(usuario);
            await _banco.SaveChangesAsync();
        }

        public async Task Remover(Usuario usuario)
        {
            _banco.Usuarios.Remove(usuario);
            await _banco.SaveChangesAsync();
        }
    }
}
