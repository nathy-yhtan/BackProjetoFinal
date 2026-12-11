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
            try
            {
                var novoPost = new PostInstagram
                {
                    ImagemUrl = dto.ImagemUrl,
                    Legenda = dto.Legenda,
                    LinkInstagram = dto.LinkInstagram,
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
            var post = await _context.PostsInstagram.FindAsync(id);
            if (post == null)
            {
                return NotFound(new { erro = "Publicação não encontrada." });
            }

            try
            {
                post.ImagemUrl = dto.ImagemUrl;
                post.Legenda = dto.Legenda;
                post.LinkInstagram = dto.LinkInstagram;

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