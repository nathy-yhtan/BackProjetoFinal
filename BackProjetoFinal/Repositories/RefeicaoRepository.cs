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
    }
}
