using Microsoft.EntityFrameworkCore;
using BackProjetoFinal.Data;
using BackProjetoFinal.Models;

namespace BackProjetoFinal.Repositories
{
    public class PratoRepository : IPratoRepository
    {
        private readonly AppDbContext _context;

        public PratoRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Prato>> ListarTudo()
        {
            return await _context.Pratos
                .ToListAsync();
        }

        public async Task Adicionar(Prato prato)
        {
            _context.Pratos.Add(prato);
            await _context.SaveChangesAsync();
        }
    }

}
