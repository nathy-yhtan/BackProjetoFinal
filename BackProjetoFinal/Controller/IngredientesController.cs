using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using BackProjetoFinal.Repositories;
using BackProjetoFinal.Service;
using Microsoft.AspNetCore.Http.HttpResults;
using BackProjetoFinal.DTOs;

namespace BackProjetoFinal.Controller
{
    [Route("api/[controller]")]
    [ApiController]
    public class IngredientesController : ControllerBase
    {
        private readonly IIngredientesService _service;

        public IngredientesController(IIngredientesService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> Get() => Ok(await _service.ListarTudo());

        [HttpPost]
        public async Task<IActionResult> Post(IngredientesDTO ingredientesDTO)
        {
            try
            {
                await _service.Criar(ingredientesDTO);
                return Ok("Ingrediente cadastrado.");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
                //erro 400: servidor não entendeu ou recusou processar a sua solicitação devido a um problema no envio dos dados pelo navegador, aplicativo ou rede
            }
        }
    }
}
