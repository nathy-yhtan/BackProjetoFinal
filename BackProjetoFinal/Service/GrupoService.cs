using BackProjetoFinal.Models;
using BackProjetoFinal.Repositories;
using BackProjetoFinal.DTOs;

namespace BackProjetoFinal.Service
{
    public class GrupoService : IGrupoService
    {
        private readonly IGrupoRepository _repository;

        public GrupoService(IGrupoRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<Grupo>> ListarTudo() =>
            await _repository.ListarTudo();

        public async Task Criar(GrupoDTO grupoDTO)
        {
            var grupo = new Grupo

            {
                Nome = grupoDTO.Nome
            };

            await _repository.Adicionar(grupo);
        }

        //put
        public async Task Atualizar(int id, GrupoDTO grupoDTO)
        {
            var grupo = await _repository.Buscar(id);

            if (grupo == null)
            {
                throw new Exception("Grupo não encontrado.");
            }

            grupo.Nome = grupoDTO.Nome;

            await _repository.Atualizar(grupo);
        }

        //delete
        public async Task Remover(int id)
        {
            var grupo = await _repository.Buscar(id);

            if (grupo == null)
            {
                throw new Exception("Grupo não encontrado.");
            }

            await _repository.Remover(grupo);
        }
    }
}