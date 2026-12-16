using BackProjetoFinal.DTOs;
using BackProjetoFinal.Models;
using BackProjetoFinal.Repositories;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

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
                NomeUsuario = dto.NomeUsuario,
                Perfil = string.IsNullOrWhiteSpace(dto.Perfil) ? "Cliente" : dto.Perfil
            };

            novoUsuario.Senha = _passwordHasher.HashPassword(novoUsuario, dto.Senha);

            await _repository.Adicionar(novoUsuario);
        }

        public async Task<string> Login(LoginDTO dto)
        {

            var nomeDigitado = dto.NomeUsuario?.Trim();
            var usuario = await _repository.BuscarPorNome(nomeDigitado!);

            if (usuario == null || !string.Equals(usuario.NomeUsuario, nomeDigitado, StringComparison.Ordinal))
            {
                throw new UnauthorizedAccessException("Usuário ou senha inválidos.");
            }

            var resultado = _passwordHasher.VerifyHashedPassword(usuario, usuario.Senha, dto.Senha);

            if (resultado == PasswordVerificationResult.Failed)
            {
                throw new UnauthorizedAccessException("Usuário ou senha inválidos.");
            }

            var key = Encoding.ASCII.GetBytes(_configuration["Jwt:Key"]!);
            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(new[]
                {
                    new Claim(ClaimTypes.NameIdentifier, usuario.Id.ToString()),
                    new Claim(ClaimTypes.Name, usuario.NomeUsuario),
                    new Claim(ClaimTypes.Role, usuario.Perfil)
                }),

                Expires = DateTime.UtcNow.AddHours(2),
                SigningCredentials = new SigningCredentials(
                    new SymmetricSecurityKey(key),
                    SecurityAlgorithms.HmacSha256Signature),
                Issuer = _configuration["Jwt:Issuer"],
                Audience = _configuration["Jwt:Audience"]
            };

            var tokenHandler = new JwtSecurityTokenHandler();
            var token = tokenHandler.CreateToken(tokenDescriptor);

            return tokenHandler.WriteToken(token);
        }
    }
}