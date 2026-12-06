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
    }
}