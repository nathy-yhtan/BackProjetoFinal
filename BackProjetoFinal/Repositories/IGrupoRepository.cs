using BackProjetoFinal.Models;

namespace BackProjetoFinal.Repositories
{
    public interface IGrupoRepository
    {
        Task<IEnumerable<Grupo>> ListarTudo();

        Task Adicionar(Grupo grupo);

        //buscar
        Task<Grupo?> Buscar(int id);

        //put
        Task Atualizar(Grupo grupo);

        //delete
        Task Remover(Grupo grupo);
    }
}
