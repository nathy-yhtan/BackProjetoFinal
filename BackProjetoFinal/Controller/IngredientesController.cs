using BackProjetoFinal.Data;
using BackProjetoFinal.DTOs;
using BackProjetoFinal.Service;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BackProjetoFinal.Controller
{
    [Route("api/[controller]")]
    [ApiController]
    public class IngredientesController : ControllerBase
    {
        private readonly IIngredientesService _service;
        private readonly AppDbContext _context;

        public IngredientesController(IIngredientesService service, AppDbContext context)
        {
            _service = service;
            _context = context;
        }

        [AllowAnonymous]
        [HttpGet]
        public async Task<IActionResult> Get() => Ok(await _service.ListarTudo());

        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<IActionResult> Post(IngredientesDTO ingredientesDTO)
        {
            try
            {
                await _service.Criar(ingredientesDTO);
                return Ok(new { mensagem = "Ingrediente cadastrado." });
            }
            catch (Exception ex)
            {
                return BadRequest(new { erro = ex.Message });
            }
        }

        [Authorize(Roles = "Admin")]
        [HttpPut("{id}")]
        public async Task<IActionResult> Put(int id, IngredientesDTO ingredientesDTO)
        {
            try
            {
                await _service.Atualizar(id, ingredientesDTO);
                return Ok(new { mensagem = "Ingrediente atualizado com sucesso." });
            }
            catch (Exception ex)
            {
                return BadRequest(new { erro = ex.Message });
            }
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> Deletar(int id)
        {
            var item = await _context.Ingredientes.FindAsync(id);
            if (item == null) return NotFound();

            // Remove também observações vinculadas ao ingrediente
            var obsVinculadas = _context.ClienteIngredientes.Where(ci => ci.IngredientesId == id);
            _context.ClienteIngredientes.RemoveRange(obsVinculadas);

            _context.Ingredientes.Remove(item);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}