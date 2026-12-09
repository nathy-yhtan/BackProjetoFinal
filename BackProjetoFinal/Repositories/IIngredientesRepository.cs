using BackProjetoFinal.Models;

namespace BackProjetoFinal.Repositories
{
    public interface IIngredientesRepository
    {
        Task<IEnumerable<Ingredientes>> ListarTudo();

        Task Adicionar(Ingredientes ingredientes);

        Task<Ingredientes?> Buscar(int id);

        Task Atualizar(Ingredientes ingredientes);

        Task Remover(Ingredientes ingredientes);
    }
}
