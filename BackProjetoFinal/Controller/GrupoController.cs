using BackProjetoFinal.Data;
using BackProjetoFinal.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BackProjetoFinal.Controller
{
    [Route("api/[controller]")]
    [ApiController]
    public class GrupoController : ControllerBase
    {
        private readonly AppDbContext _context;

        public GrupoController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/Grupo
        [AllowAnonymous]
        [HttpGet]
        public async Task<IActionResult> GetGrupos()
        {
            var grupos = await _context.Grupos
                .Select(g => new { g.Id, g.Nome })
                .ToListAsync();

            return Ok(grupos);
        }

        // POST: api/Grupo
        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<IActionResult> CriarGrupo([FromBody] Grupo grupo)
        {
            if (string.IsNullOrWhiteSpace(grupo.Nome))
            {
                return BadRequest(new { erro = "O nome do grupo é obrigatório." });
            }

            var novoGrupo = new Grupo { Nome = grupo.Nome.Trim() };
            _context.Grupos.Add(novoGrupo);
            await _context.SaveChangesAsync();

            return Ok(new { novoGrupo.Id, novoGrupo.Nome });
        }

        // DELETE: api/Grupo/{id}
        [Authorize(Roles = "Admin")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeletarGrupo(int id)
        {
            var grupo = await _context.Grupos.FindAsync(id);
            if (grupo == null)
            {
                return NotFound(new { erro = "Grupo não encontrado." });
            }

            bool possuiIngredientes = await _context.Ingredientes.AnyAsync(i => i.GrupoId == id);
            if (possuiIngredientes)
            {
                return BadRequest(new { erro = "Não é possível excluir este grupo porque existem ingredientes vinculados a ele." });
            }

            _context.Grupos.Remove(grupo);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}