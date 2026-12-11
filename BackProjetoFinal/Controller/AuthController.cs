using BackProjetoFinal.Data;
using BackProjetoFinal.DTOs;
using BackProjetoFinal.Service;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace BackProjetoFinal.Controller
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        [Authorize(Roles = "Admin")]
        [HttpPost("registrar")]
        public async Task<IActionResult> Registrar([FromBody] LoginDTO dto)
        {
            try
            {
                await _authService.Registrar(dto);
                return Ok(new { mensagem = "Usuário cadastrado com sucesso." });
            }
            catch (Exception ex)
            {
                return BadRequest(new { erro = ex.Message });
            }
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDTO dto)
        {
            try
            {
                var token = await _authService.Login(dto);

                //le dentro do token pra devolver ao frontend
                var handler = new JwtSecurityTokenHandler();
                var jwtToken = handler.ReadJwtToken(token);
                var perfil = jwtToken.Claims.FirstOrDefault(c => c.Type == "role" || c.Type == ClaimTypes.Role)?.Value ?? "Cliente";

                return Ok(new { token, usuario = dto.NomeUsuario, perfil });
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(new { erro = ex.Message });
            }
        }

        [Authorize(Roles = "Admin")]
        [HttpGet("clientes")]
        public async Task<IActionResult> ListarClientes([FromServices] AppDbContext context)
        {
            var clientes = await context.Usuarios
                .Where(u => u.Perfil == "Cliente")
                .Select(u => new { u.Id, u.NomeUsuario })
                .ToListAsync();

            return Ok(clientes);
        }
    }
}