using BackProjetoFinal.Data;
using BackProjetoFinal.DTOs;
using BackProjetoFinal.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace BackProjetoFinal.Controller
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class ClienteIngredienteController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ClienteIngredienteController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet("meus")]
        public async Task<IActionResult> GetMinhasObservacoes()
        {
            var userIdStr = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (!int.TryParse(userIdStr, out int usuarioId)) return Unauthorized();

            var lista = await _context.ClienteIngredientes
                .Where(ci => ci.UsuarioId == usuarioId)
                .Select(ci => new
                {
                    ci.IngredientesId,
                    ci.ObservacaoQuantidade
                })
                .ToListAsync();

            return Ok(lista);
        }

        [Authorize(Roles = "Admin")]
        [HttpGet("todas")]
        public async Task<IActionResult> GetTodasObservacoes()
        {
            var lista = await _context.ClienteIngredientes
                .Select(ci => new
                {
                    ci.UsuarioId,
                    ci.IngredientesId,
                    ci.ObservacaoQuantidade
                })
                .ToListAsync();

            return Ok(lista);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<IActionResult> DefinirQuantidade([FromBody] ClienteIngredienteDTO dto)
        {
            var existente = await _context.ClienteIngredientes
                .FirstOrDefaultAsync(ci => ci.UsuarioId == dto.UsuarioId && ci.IngredientesId == dto.IngredientesId);

            if (existente != null)
            {
                existente.ObservacaoQuantidade = dto.ObservacaoQuantidade.Trim();
            }
            else
            {
                _context.ClienteIngredientes.Add(new ClienteIngrediente
                {
                    UsuarioId = dto.UsuarioId,
                    IngredientesId = dto.IngredientesId,
                    ObservacaoQuantidade = dto.ObservacaoQuantidade.Trim()
                });
            }

            await _context.SaveChangesAsync();
            return Ok(new { mensagem = "Quantidade personalizada salva com sucesso!" });
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("{usuarioId}/{ingredientesId}")]
        public async Task<IActionResult> RemoverObservacao(int usuarioId, int ingredientesId)
        {
            var obs = await _context.ClienteIngredientes
                .FirstOrDefaultAsync(ci => ci.UsuarioId == usuarioId && ci.IngredientesId == ingredientesId);

            if (obs == null)
            {
                return NotFound(new { erro = "Observação não encontrada para este cliente e ingrediente." });
            }

            _context.ClienteIngredientes.Remove(obs);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}