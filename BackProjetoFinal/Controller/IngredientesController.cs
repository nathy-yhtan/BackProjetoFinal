using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using BackProjetoFinal.Repositories;

namespace BackProjetoFinal.Controller
{
    public class IngredientesController : ControllerBase
    {
        private readonly IIngredientesRepository _repository;


        //injecao de dependencia
        public IngredientesController(IIngredientesRepository repository)
        {
            _repository = repository;
        }


        [HttpGet]
        public async Task<IActionResult> Get() => Ok(await _repository.ListarTudo());
    }
}
