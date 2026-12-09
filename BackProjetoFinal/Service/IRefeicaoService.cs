using BackProjetoFinal.DTOs;
using BackProjetoFinal.Models;

namespace BackProjetoFinal.Service
{
    public interface IRefeicaoService
    {
        Task<IEnumerable<Refeicao>> ListarTudo();

        Task Criar(RefeicaoDTO refeicaoDTO);

        Task Atualizar(int id, RefeicaoDTO refeicaoDTO);

        Task Remover(int id);
    }
}
