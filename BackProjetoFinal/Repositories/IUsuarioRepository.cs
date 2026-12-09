using BackProjetoFinal.Models;

namespace BackProjetoFinal.Repositories
{
    public interface IUsuarioRepository
    {
        Task<Usuario?> BuscarPorNome(String nomeUsuario);

        Task Adicionar(Usuario usuario);
    }
}
