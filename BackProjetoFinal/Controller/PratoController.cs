using BackProjetoFinal.DTOs;
using BackProjetoFinal.Repositories;
using BackProjetoFinal.Service;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace BackProjetoFinal.Controller
{
    [Route("api/[controller]")]
    [ApiController]
    public class PratoController : ControllerBase
    {
        private readonly IPratoService _service;

        public PratoController(IPratoService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> Get() => Ok(await _service.ListarTudo());

        [Authorize]
        [HttpPost]
        public async Task<IActionResult> Post(PratoDTO pratoDTO)
        {
            try
            {
                await _service.Criar(pratoDTO);
                return Ok("Prato cadastrado.");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
                //erro 400: servidor não entendeu ou recusou processar a sua solicitação devido a um problema no envio dos dados pelo navegador, aplicativo ou rede
            }
        }

        [Authorize]
        [HttpPut("{id}")]
        public async Task<IActionResult> Put(int id, PratoDTO pratoDTO)
        {
            try
            {
                await _service.Atualizar(id, pratoDTO);
                return Ok(new { mensagem = "Prato atualizado com sucesso." });
            }
            catch (Exception ex)
            {
                return BadRequest(ex);
            }
        }

        [Authorize]
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                await _service.Remover(id);
                return Ok(new { mensagem = "Prato deletado com sucesso." });
            }
            catch (Exception ex)
            {
                return BadRequest(ex);
            }
        }
    }
}
