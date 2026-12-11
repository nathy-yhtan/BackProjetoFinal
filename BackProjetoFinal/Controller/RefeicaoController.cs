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
    public class RefeicaoController : ControllerBase
    {
        private readonly IRefeicaoService _service;

        public RefeicaoController(IRefeicaoService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> Get() => Ok(await _service.ListarTudo());

        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<IActionResult> Post(RefeicaoDTO refeicaoDTO)
        {
            try
            {
                await _service.Criar(refeicaoDTO);
                return Ok("Refeição cadastrada.");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
                //erro 400: servidor não entendeu ou recusou processar a sua solicitação devido a um problema no envio dos dados pelo navegador, aplicativo ou rede
            }
        }

        [Authorize(Roles = "Admin")]
        [HttpPut("{id}")]
        public async Task<IActionResult> Put(int id, RefeicaoDTO refeicaoDTO)
        {
            try
            {
                await _service.Atualizar(id, refeicaoDTO);
                return Ok(new { mensagem = "Refeição atualizada com sucesso." });
            }
            catch (Exception ex)
            {
                return BadRequest(ex);
            }
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                await _service.Remover(id);
                return Ok(new { mensagem = "Refeição deletada com sucesso." });
            }
            catch (Exception ex)
            {
                return BadRequest(ex);
            }
        }
    }
}
