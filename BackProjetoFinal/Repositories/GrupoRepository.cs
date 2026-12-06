using Microsoft.EntityFrameworkCore;
using BackProjetoFinal.Data;
using BackProjetoFinal.Models;

namespace BackProjetoFinal.Repositories
{
    public class GrupoRepository : IGrupoRepository
    {
        private readonly AppDbContext _context;

        public GrupoRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Grupo>> ListarTudo()
        {
            return await _context.Grupos
                .ToListAsync();
        }

        public async Task Adicionar(Grupo grupo)
        {
            await _context.Grupos.AddAsync(grupo);
            await _context.SaveChangesAsync();
        }
    }
}
