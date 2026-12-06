using Microsoft.EntityFrameworkCore;
using BackProjetoFinal.Data;
using BackProjetoFinal.Models;

namespace BackProjetoFinal.Repositories
{
    public class IngredientesRepository :IIngredientesRepository
    {
        private readonly AppDbContext _context;

        public IngredientesRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Ingredientes>> ListarTudo()
        {
            return await _context.Ingredientes
                .ToListAsync();
        }

        public async Task Adicionar(Ingredientes ingredientes)
        {
            await _context.Ingredientes.AddAsync(ingredientes);
            await _context.SaveChangesAsync();
        }
    }
}
