using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using BackProjetoFinal.Repositories;

namespace BackProjetoFinal.Controller
{
    public class PratoController : ControllerBase
    {
        private readonly IPratoRepository _repository;

        public PratoController(IPratoRepository repository)
        {
            _repository = repository;
        }

        [HttpGet]
        public async Task<IActionResult> Get() => Ok(await _repository.ListarTudo());
    }
}
