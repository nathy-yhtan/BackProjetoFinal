using BackProjetoFinal.DTOs;
using BackProjetoFinal.Models;

namespace BackProjetoFinal.Service
{
    public interface IGrupoService
    {
        Task<IEnumerable<Grupo>> ListarTudo();

        Task Criar(GrupoDTO grupoDTO);

        Task Atualizar(int id, GrupoDTO grupoDTO);

        Task Remover(int id);
    }
}
