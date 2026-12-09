using BackProjetoFinal.Models;
using BackProjetoFinal.DTOs;

namespace BackProjetoFinal.Service
{
    public interface IPratoService
    {
        Task<IEnumerable<Prato>> ListarTudo();

        Task Criar(PratoDTO pratoDTO);

        Task Atualizar(int id, PratoDTO pratoDTO);

        Task Remover(int id);
    }
}
