using Estoque3D.DTOs;
using Estoque3D.Models;
using Estoque3D.Repositories;

namespace Estoque3D.Services
{
    public class MaterialServico : IMaterialServico
    {
        private readonly IMaterialRepositorio _repositorio;

        public MaterialServico(IMaterialRepositorio repositorio)
        {
            _repositorio = repositorio;
        }

        public async Task<IEnumerable<Material>> ListarTodos()
        {
            return await _repositorio.ListarTodos();
        }

        public async Task<Material> BuscarPorId(int id)
        {
            var material = await _repositorio.BuscarPorId(id);

            if (material == null)
            {
                throw new KeyNotFoundException("Material não encontrado");
            }

            return material;
        }

        public async Task<Material> Criar(MaterialDTO dados)
        {
            var material = new Material
            {
                Nome = dados.Nome,
                TemperaturaBico = dados.TemperaturaBico,
                TemperaturaMesa = dados.TemperaturaMesa
            };

            await _repositorio.Adicionar(material);
            return material;
        }

        public async Task Atualizar(int id, MaterialDTO dados)
        {
            var material = await _repositorio.BuscarPorId(id);

            if (material == null)
            {
                throw new KeyNotFoundException("Material não encontrado");
            }

            material.Nome = dados.Nome;
            material.TemperaturaBico = dados.TemperaturaBico;
            material.TemperaturaMesa = dados.TemperaturaMesa;

            await _repositorio.Atualizar(material);
        }

        public async Task Remover(int id)
        {
            var material = await _repositorio.BuscarPorId(id);

            if (material == null)
            {
                throw new KeyNotFoundException("Material não encontrado");
            }

            await _repositorio.Remover(material);
        }
    }
}
