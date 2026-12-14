using BackProjetoFinal.Data;
using BackProjetoFinal.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BackProjetoFinal.Controller
{
    [Route("api/[controller]")]
    [ApiController]
    public class RefeicaoController : ControllerBase
    {
        private readonly AppDbContext _context;

        public RefeicaoController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/Refeicao
        [AllowAnonymous]
        [HttpGet]
        public async Task<IActionResult> GetRefeicoes()
        {
            var refeicoes = await _context.Refeicoes
                .Select(r => new { r.Id, r.Nome })
                .ToListAsync();

            return Ok(refeicoes);
        }

        // POST: api/Refeicao
        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<IActionResult> CriarRefeicao([FromBody] Refeicao refeicao)
        {
            if (string.IsNullOrWhiteSpace(refeicao.Nome))
            {
                return BadRequest(new { erro = "O nome da refeição é obrigatório." });
            }

            var novaRefeicao = new Refeicao { Nome = refeicao.Nome.Trim() };
            _context.Refeicoes.Add(novaRefeicao);
            await _context.SaveChangesAsync();

            return Ok(new { novaRefeicao.Id, novaRefeicao.Nome });
        }

        // DELETE: api/Refeicao/{id}
        [Authorize(Roles = "Admin")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeletarRefeicao(int id)
        {
            var refeicao = await _context.Refeicoes.FindAsync(id);
            if (refeicao == null)
            {
                return NotFound(new { erro = "Refeição não encontrada." });
            }

            bool possuiIngredientes = await _context.Ingredientes.AnyAsync(i => i.RefeicaoId == id);
            bool possuiPratos = await _context.Pratos.AnyAsync(p => p.RefeicaoId == id);

            if (possuiIngredientes || possuiPratos)
            {
                return BadRequest(new { erro = "Não é possível excluir esta refeição porque existem ingredientes ou pratos vinculados a ela." });
            }

            _context.Refeicoes.Remove(refeicao);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}