using BackProjetoFinal.Data;
using BackProjetoFinal.DTOs;
using BackProjetoFinal.Service;
using Microsoft.AspNetCore.Authorization;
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
        private readonly AppDbContext _context;

        public AuthController(IAuthService authService, AppDbContext context)
        {
            _authService = authService;
            _context = context;
        }

        [Authorize(Roles = "Admin")]
        [HttpPost("registrar")]
        public async Task<IActionResult> Registrar([FromBody] LoginDTO dto)
        {
            try
            {
                await _authService.Registrar(dto);
                return Ok(new { mensagem = "Usuário registrado com sucesso!" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { erro = ex.Message });
            }
        }

        [AllowAnonymous]
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDTO dto)
        {
            try
            {
                var token = await _authService.Login(dto);

                var handler = new JwtSecurityTokenHandler();
                var jwtToken = handler.ReadJwtToken(token);
                var perfil = jwtToken.Claims.FirstOrDefault(c => c.Type == "role" || c.Type == ClaimTypes.Role)?.Value ?? "Cliente";
                var nomeOficial = jwtToken.Claims.FirstOrDefault(c => c.Type == "unique_name" || c.Type == ClaimTypes.Name)?.Value ?? dto.NomeUsuario;

                return Ok(new
                {
                    token,
                    usuario = nomeOficial,
                    perfil
                });
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(new { erro = ex.Message });
            }
        }

        [Authorize(Roles = "Admin")]
        [HttpGet("clientes")]
        public async Task<IActionResult> GetClientes()
        {
            var clientes = await _context.Usuarios
                .Where(u => u.Perfil == "Cliente")
                .Select(u => new { u.Id, u.NomeUsuario })
                .ToListAsync();

            return Ok(clientes);
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("clientes/{id}")]
        public async Task<IActionResult> ExcluirCliente(int id)
        {
            var cliente = await _context.Usuarios
                .FirstOrDefaultAsync(u => u.Id == id && u.Perfil == "Cliente");

            if (cliente == null)
            {
                return NotFound(new { erro = "Cliente não encontrado." });
            }

            var observacoes = _context.ClienteIngredientes.Where(ci => ci.UsuarioId == id);
            _context.ClienteIngredientes.RemoveRange(observacoes);

            var pratos = await _context.Pratos
                .Include(p => p.Ingredientes)
                .Where(p => p.UsuarioId == id)
                .ToListAsync();

            foreach (var prato in pratos)
            {
                prato.Ingredientes?.Clear();
            }

            _context.Pratos.RemoveRange(pratos);

            _context.Usuarios.Remove(cliente);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}