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
    public class PratoController : ControllerBase
    {
        private readonly AppDbContext _context;

        public PratoController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetPratos()
        {
            var userIdStr = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var perfil = User.FindFirst(ClaimTypes.Role)?.Value ?? User.FindFirst("role")?.Value;

            var query = _context.Pratos
                .Include(p => p.Ingredientes)
                .Include(p => p.Usuario)
                .Include(p => p.Refeicao)
                .AsQueryable();

            if (perfil != "Admin" && int.TryParse(userIdStr, out int usuarioId))
            {
                query = query.Where(p => p.UsuarioId == usuarioId);
            }

            var pratos = await query
                .Select(p => new
                {
                    p.Id,
                    p.Nome,
                    p.UsuarioId,
                    NomeCliente = p.Usuario != null ? p.Usuario.NomeUsuario : "Geral",
                    p.RefeicaoId,
                    NomeRefeicao = p.Refeicao != null ? p.Refeicao.Nome : "Sem refeição",
                    p.CriadoPorAdmin,
                    Ingredientes = p.Ingredientes.Select(i => new { i.Id, i.Nome })
                })
                .ToListAsync();

            return Ok(pratos);
        }

        [HttpPost]
        public async Task<IActionResult> CriarPrato([FromBody] PratoDTO dto)
        {
            var userIdStr = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var perfil = User.FindFirst(ClaimTypes.Role)?.Value ?? User.FindFirst("role")?.Value;

            int? donoDoPratoId = dto.UsuarioId;
            if (perfil != "Admin" && int.TryParse(userIdStr, out int clienteLogadoId))
            {
                donoDoPratoId = clienteLogadoId;
            }

            if (donoDoPratoId == null)
            {
                return BadRequest(new { erro = "Selecione o cliente para este prato." });
            }

            var ingredientes = await _context.Ingredientes
                .Where(i => dto.IngredientesIds.Contains(i.Id))
                .ToListAsync();

            if (ingredientes.Any(i => i.RefeicaoId != dto.RefeicaoId))
            {
                return BadRequest(new { erro = "Todos os ingredientes devem pertencer à mesma refeição selecionada para o prato." });
            }

            var prato = new Prato
            {
                Nome = dto.Nome.Trim(),
                UsuarioId = donoDoPratoId,
                RefeicaoId = dto.RefeicaoId,
                CriadoPorAdmin = (perfil == "Admin"),
                Ingredientes = ingredientes
            };

            _context.Pratos.Add(prato);
            await _context.SaveChangesAsync();

            return Ok(new { mensagem = "Prato salvo com sucesso!", id = prato.Id });
        }

        [Authorize]
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeletarPrato(int id)
        {
            var prato = await _context.Pratos
                .Include(p => p.Ingredientes)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (prato == null)
            {
                return NotFound(new { erro = "Prato não encontrado." });
            }

            var perfil = User.FindFirst(System.Security.Claims.ClaimTypes.Role)?.Value;
            var userIdStr = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            int.TryParse(userIdStr, out int usuarioLogadoId);

            if (perfil != "Admin")
            {
                // Cliente só pode excluir pratos que ele mesmo criou
                if (prato.UsuarioId != usuarioLogadoId || prato.CriadoPorAdmin)
                {
                    return Forbid();
                }
            }

            prato.Ingredientes?.Clear();
            _context.Pratos.Remove(prato);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}