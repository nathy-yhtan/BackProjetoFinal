using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using BackProjetoFinal.Repositories;

namespace BackProjetoFinal.Controller
{
    public class RefeicaoController : ControllerBase
    {
        private readonly IRefeicaoRepository _repository;

        public RefeicaoController(IRefeicaoRepository repository)
        {
            _repository = repository;
        }

        [HttpGet]
        public async Task<IActionResult> Get() => Ok(await _repository.ListarTudo());
    }
}
