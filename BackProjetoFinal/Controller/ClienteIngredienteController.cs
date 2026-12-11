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

        // GET: api/ClienteIngrediente/meus (Retorna as quantidades do usuário logado)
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

        // POST: api/ClienteIngrediente (Admin define ou atualiza a quantidade de um cliente)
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
    }
}