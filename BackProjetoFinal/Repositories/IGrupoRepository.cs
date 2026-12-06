using BackProjetoFinal.Models;

namespace BackProjetoFinal.Repositories
{
    public interface IGrupoRepository
    {
        Task<IEnumerable<Grupo>> ListarTudo();

        Task Adicionar(Grupo grupo);
    }
}
