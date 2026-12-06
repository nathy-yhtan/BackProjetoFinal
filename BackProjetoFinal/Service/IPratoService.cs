using BackProjetoFinal.Models;
using BackProjetoFinal.DTOs;

namespace BackProjetoFinal.Service
{
    public interface IPratoService
    {
        Task<IEnumerable<Prato>> ListarTudo();

        Task Criar(PratoDTO pratoDTO);
    }
}
