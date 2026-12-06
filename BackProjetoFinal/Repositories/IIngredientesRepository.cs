using BackProjetoFinal.Models;

namespace BackProjetoFinal.Repositories
{
    public interface IIngredientesRepository
    {
        Task<IEnumerable<Ingredientes>> ListarTudo();

        Task Adicionar(Ingredientes ingredientes);
    }
}
