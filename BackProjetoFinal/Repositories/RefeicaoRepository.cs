using Microsoft.EntityFrameworkCore;
using BackProjetoFinal.Data;
using BackProjetoFinal.Models;

namespace BackProjetoFinal.Repositories
{
    public class RefeicaoRepository : IRefeicaoRepository
    {
        private readonly AppDbContext _context;

        public RefeicaoRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Refeicao>> ListarTudo()
        {
            return await _context.Refeicoes
                .ToListAsync();
        }

        public async Task Adicionar(Refeicao refeicao)
        {
            await _context.Refeicoes.AddAsync(refeicao);
            await _context.SaveChangesAsync();
        }

        public async Task<Refeicao?> Buscar(int id)
        {
            return await _context.Refeicoes.FindAsync(id);
        }

        public async Task Atualizar(Refeicao refeicao)
        {
            _context.Refeicoes.Update(refeicao);
            await _context.SaveChangesAsync();
        }

        public async Task Remover(Refeicao refeicao)
        {
            _context.Refeicoes.Remove(refeicao);
            await _context.SaveChangesAsync();
        }
    }
}
