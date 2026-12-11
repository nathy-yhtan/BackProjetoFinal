using BackProjetoFinal.Data;
using BackProjetoFinal.DTOs;
using BackProjetoFinal.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BackProjetoFinal.Controller
{
    [Route("api/[controller]")]
    [ApiController]
    public class InstagramController : ControllerBase
    {
        private readonly AppDbContext _context;

        public InstagramController(AppDbContext context)
        {
            _context = context;
        }

        //feed na primeira aba
        [HttpGet]
        public async Task<ActionResult<IEnumerable<PostInstagram>>> Get()
        {
            var posts = await _context.PostsInstagram
                .OrderByDescending(p => p.DataPublicacao)
                .ToListAsync();

            return Ok(posts);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<PostInstagram>> GetById(int id)
        {
            var post = await _context.PostsInstagram.FindAsync(id);

            if (post == null)
            {
                return NotFound(new { erro = "Publicação não encontrada." });
            }

            return Ok(post);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<ActionResult<PostInstagram>> Post([FromBody] PostInstagramDTO dto)
        {
            if (string.IsNullOrWhiteSpace(dto.ImagemUrl) &&
                string.IsNullOrWhiteSpace(dto.Legenda) &&
                string.IsNullOrWhiteSpace(dto.LinkInstagram))
            {
                return BadRequest(new { erro = "Informe ao menos a URL da imagem, a legenda ou o link do Instagram." });
            }

            try
            {
                var novoPost = new PostInstagram
                {
                    ImagemUrl = string.IsNullOrWhiteSpace(dto.ImagemUrl) ? null : dto.ImagemUrl.Trim(),
                    Legenda = string.IsNullOrWhiteSpace(dto.Legenda) ? null : dto.Legenda.Trim(),
                    LinkInstagram = string.IsNullOrWhiteSpace(dto.LinkInstagram) ? null : dto.LinkInstagram.Trim(),
                    DataPublicacao = DateTime.UtcNow
                };

                _context.PostsInstagram.Add(novoPost);
                await _context.SaveChangesAsync();

                return CreatedAtAction(nameof(GetById), new { id = novoPost.Id }, novoPost);
            }
            catch (Exception ex)
            {
                return BadRequest(new { erro = $"Erro ao publicar post: {ex.Message}" });
            }
        }

        [Authorize(Roles = "Admin")]
        [HttpPut("{id}")]
        public async Task<IActionResult> Put(int id, [FromBody] PostInstagramDTO dto)
        {
            // 1. Impede que o post seja editado deixando todos os campos em branco
            if (string.IsNullOrWhiteSpace(dto.ImagemUrl) &&
                string.IsNullOrWhiteSpace(dto.Legenda) &&
                string.IsNullOrWhiteSpace(dto.LinkInstagram))
            {
                return BadRequest(new { erro = "Informe ao menos a URL da imagem, a legenda ou o link do Instagram." });
            }

            var post = await _context.PostsInstagram.FindAsync(id);
            if (post == null)
            {
                return NotFound(new { erro = "Publicação não encontrada." });
            }

            try
            {
                // 2. Normaliza campos vazios para null e remove espaços extras nas pontas
                post.ImagemUrl = string.IsNullOrWhiteSpace(dto.ImagemUrl) ? null : dto.ImagemUrl.Trim();
                post.Legenda = string.IsNullOrWhiteSpace(dto.Legenda) ? null : dto.Legenda.Trim();
                post.LinkInstagram = string.IsNullOrWhiteSpace(dto.LinkInstagram) ? null : dto.LinkInstagram.Trim();

                await _context.SaveChangesAsync();
                return Ok(new { mensagem = "Publicação atualizada com sucesso." });
            }
            catch (Exception ex)
            {
                return BadRequest(new { erro = $"Erro ao atualizar post: {ex.Message}" });
            }
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var post = await _context.PostsInstagram.FindAsync(id);
            if (post == null)
            {
                return NotFound(new { erro = "Publicação não encontrada." });
            }

            try
            {
                _context.PostsInstagram.Remove(post);
                await _context.SaveChangesAsync();
                return Ok(new { mensagem = "Publicação removida com sucesso." });
            }
            catch (Exception ex)
            {
                return BadRequest(new { erro = $"Erro ao remover post: {ex.Message}" });
            }
        }
    }
}