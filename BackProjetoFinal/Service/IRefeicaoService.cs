using BackProjetoFinal.DTOs;
using BackProjetoFinal.Models;

namespace BackProjetoFinal.Service
{
    public interface IRefeicaoService
    {
        Task<IEnumerable<Refeicao>> ListarTudo();

        Task Criar(RefeicaoDTO refeicaoDTO);
    }
}
