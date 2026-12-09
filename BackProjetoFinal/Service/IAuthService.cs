using BackProjetoFinal.DTOs;

namespace BackProjetoFinal.Service
{
    public interface IAuthService
    {
        Task Registrar(LoginDTO dto);

        Task<string> Login(LoginDTO dto);
    }
}
