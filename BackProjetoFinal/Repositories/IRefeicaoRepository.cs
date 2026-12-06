using System.Collections;
using BackProjetoFinal.Models;

namespace BackProjetoFinal.Repositories
{
    public interface IRefeicaoRepository
    {
        Task<IEnumerable<Refeicao>> ListarTudo();

        Task Adicionar(Refeicao refeicao);
    }
}
