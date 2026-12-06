using BackProjetoFinal.DTOs;
using BackProjetoFinal.Models;

namespace BackProjetoFinal.Service
{
    public interface IIngredientesService
    {
        Task<IEnumerable<Ingredientes>> ListarTudo();

        Task Criar(IngredientesDTO ingredientesDTO);
    }
}
