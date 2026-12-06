using BackProjetoFinal.DTOs;
using BackProjetoFinal.Models;
using BackProjetoFinal.Repositories;

namespace BackProjetoFinal.Service
{
    public class IngredientesService : IIngredientesService
    {
        private readonly IIngredientesRepository _repository;

        public IngredientesService(IIngredientesRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<Ingredientes>> ListarTudo() =>
            await _repository.ListarTudo();

        public async Task Criar(IngredientesDTO ingredientesDTO)
        {
            var ingredientes = new Ingredientes

            {
                Nome = ingredientesDTO.Nome,
                GrupoId = ingredientesDTO.GrupoId,
                RefeicaoId = ingredientesDTO.RefeicaoId
            };

            await _repository.Adicionar(ingredientes);
        }
    }
}
