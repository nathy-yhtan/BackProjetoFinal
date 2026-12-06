using System.Collections;
using BackProjetoFinal.Models;

namespace BackProjetoFinal.Repositories
{
    public interface IPratoRepository
    {
        Task<IEnumerable<Prato>> ListarTudo();

        Task Adicionar(Prato prato);
    }
}
