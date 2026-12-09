using System.Collections;
using BackProjetoFinal.Models;

namespace BackProjetoFinal.Repositories
{
    public interface IRefeicaoRepository
    {
        Task<IEnumerable<Refeicao>> ListarTudo();

        Task Adicionar(Refeicao refeicao);

        Task<Refeicao?> Buscar(int id);

        Task Atualizar(Refeicao refeicao);

        Task Remover(Refeicao refeicao);
    }
}
