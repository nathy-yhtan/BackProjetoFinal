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
                .Include(p => p.Ingredientes)
                .ToListAsync();
        }

        public async Task Adicionar(Prato prato)
        {
            _context.Pratos.Add(prato);
            await _context.SaveChangesAsync();
        }

        public async Task<Prato?> Buscar(int id)
        {
            return await _context.Pratos.FindAsync(id);
        }

        public async Task Atualizar(Prato prato)
        {
            _context.Pratos.Update(prato);
            await _context.SaveChangesAsync();
        }

        public async Task Remover(Prato prato)
        {
            _context.Pratos.Remove(prato);
            await _context.SaveChangesAsync();
        }
    }

}
