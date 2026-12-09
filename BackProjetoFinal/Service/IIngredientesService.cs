using BackProjetoFinal.DTOs;
using BackProjetoFinal.Models;

namespace BackProjetoFinal.Service
{
    public interface IIngredientesService
    {
        Task<IEnumerable<Ingredientes>> ListarTudo();

        Task Criar(IngredientesDTO ingredientesDTO);

        Task Atualizar(int id, IngredientesDTO ingredientesDTO);

        Task Remover(int id);
    }
}
