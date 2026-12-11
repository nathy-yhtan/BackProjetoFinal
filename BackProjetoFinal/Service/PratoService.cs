using BackProjetoFinal.Data;
using BackProjetoFinal.DTOs;
using BackProjetoFinal.Models;
using BackProjetoFinal.Repositories;
using Microsoft.EntityFrameworkCore;

namespace BackProjetoFinal.Service
{
    public class PratoService : IPratoService
    {
        private readonly IPratoRepository _repository;
        private readonly AppDbContext _context;

        public PratoService(IPratoRepository repository, AppDbContext context)
        {
            _repository = repository;
            _context = context;
        }

        public async Task<IEnumerable<Prato>> ListarTudo() =>
            await _repository.ListarTudo();

        public async Task Criar(PratoDTO pratoDTO)
        {
            var ingredientesSelecionados = await _context.Ingredientes
                .Where(i => pratoDTO.IngredientesIds.Contains(i.Id))
                .ToListAsync();

            var prato = new Prato
            {
                Nome = pratoDTO.Nome,
                Ingredientes = ingredientesSelecionados
            };

            await _repository.Adicionar(prato);
        }

        public async Task Atualizar(int id, PratoDTO pratoDTO)
        {
            var prato = await _context.Pratos
                .Include(p => p.Ingredientes)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (prato == null)
            {
                throw new Exception("Prato não encontrado.");
            }

            prato.Nome = pratoDTO.Nome;

            if (pratoDTO.IngredientesIds != null)
            {
                var novosIngredientes = await _context.Ingredientes
                    .Where(i => pratoDTO.IngredientesIds.Contains(i.Id))
                    .ToListAsync();

                prato.Ingredientes = novosIngredientes;
            }

            await _repository.Atualizar(prato);
        }

        public async Task Remover(int id)
        {
            var prato = await _repository.Buscar(id);

            if (prato == null)
            {
                throw new Exception("Prato não encontrado.");
            }

            await _repository.Remover(prato);
        }
    }
}