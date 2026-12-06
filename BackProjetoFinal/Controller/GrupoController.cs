using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using BackProjetoFinal.Repositories;

namespace BackProjetoFinal.Controller
{
    public class GrupoController : ControllerBase
    {
        private readonly IGrupoRepository _repository;

        public GrupoController(IGrupoRepository repository)
        {
            _repository = repository;
        }

        [HttpGet]
        public async Task<IActionResult> Get() => Ok(await _repository.ListarTudo());
    }
}
