using BackProjetoFinal.DTOs;
using BackProjetoFinal.Models;

namespace BackProjetoFinal.Service
{
    public interface IGrupoService
    {
        Task<IEnumerable<Grupo>> ListarTudo();

        Task Criar(GrupoDTO grupoDTO);
    }
}
