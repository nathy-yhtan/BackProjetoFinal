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

        public async Task Atualizar(int id, IngredientesDTO ingredientesDTO)
        {
            var ingredientes = await _repository.Buscar(id);

            if (ingredientes == null)
            {
                throw new Exception("Ingrediente não encontrado.");
            }

            ingredientes.Nome = ingredientesDTO.Nome;
            ingredientes.GrupoId = ingredientesDTO.GrupoId;
            ingredientes.RefeicaoId = ingredientesDTO.RefeicaoId;

            await _repository.Atualizar(ingredientes);
        }

        public async Task Remover(int id)
        {
            var ingredientes = await _repository.Buscar(id);

            if (ingredientes == null)
            {
                throw new Exception("Ingrediente não encontrado.");
            }

            await _repository.Remover(ingredientes);
        }
    }
}
