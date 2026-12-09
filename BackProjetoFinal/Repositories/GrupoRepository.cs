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

        //buscar no B.D.
        public async Task<Grupo?> Buscar(int id)
        {
            return await _context.Grupos.FindAsync(id);
        }

        //put
        public async Task Atualizar(Grupo grupo)
        {
            _context.Grupos.Update(grupo);
            await _context.SaveChangesAsync();
        }

        //delete
        public async Task Remover(Grupo grupo)
        {
            _context.Grupos.Remove(grupo);
            await _context.SaveChangesAsync();
        }
    }
}
