using BackProjetoFinal.DTOs;
using BackProjetoFinal.Models;
using BackProjetoFinal.Repositories;
using Microsoft.AspNetCore.Identity;

namespace BackProjetoFinal.Service
{
    public class AuthService : IAuthService
    {
        private readonly IUsuarioRepository _repository;

        private readonly IConfiguration _configuration;

        private readonly PasswordHasher<Usuario> _passwordHasher = new();

        public AuthService(IUsuarioRepository repository, IConfiguration configuration)
        {
            _repository = repository;
            _configuration = configuration;
        }

        public async Task Registrar(LoginDTO dto)
        {
            var existente = await _repository.BuscarPorNome(dto.NomeUsuario);

            if (existente != null)
            {
                throw new Exception("Esse nome de usuário já existe.");
            }

            var novoUsuario = new Usuario
            {
                NomeUsuario = dto.NomeUsuario
            };

            novoUsuario.Senha = _passwordHasher.HashPassword(novoUsuario, dto.Senha);
        }

        public async Task<string> Login(LoginDTO dto)
        {
            var usuario = await _repository.BuscarPorNome(dto.NomeUsuario);

            if (usuario == null)
            {
                throw new UnauthorizedAccessException("Usuário ou senha inválidos.");
            }
        }
    }
}
