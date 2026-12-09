using System.Collections;
using BackProjetoFinal.Models;

namespace BackProjetoFinal.Repositories
{
    public interface IPratoRepository
    {
        Task<IEnumerable<Prato>> ListarTudo();

        Task Adicionar(Prato prato);

        Task<Prato?> Buscar(int id);

        Task Atualizar(Prato prato);

        Task Remover(Prato prato);
    }
}
