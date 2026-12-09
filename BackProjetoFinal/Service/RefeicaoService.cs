using BackProjetoFinal.DTOs;
using BackProjetoFinal.Models;
using BackProjetoFinal.Repositories;

namespace BackProjetoFinal.Service
{
    public class RefeicaoService : IRefeicaoService
    {
        private readonly IRefeicaoRepository _repository;

        public RefeicaoService(IRefeicaoRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<Refeicao>> ListarTudo() =>
            await _repository.ListarTudo();

        public async Task Criar(RefeicaoDTO refeicaoDTO)
        {
            var refeicao = new Refeicao

            {
                Nome = refeicaoDTO.Nome
            };

            await _repository.Adicionar(refeicao);
        }

        public async Task Atualizar(int id, RefeicaoDTO refeicaoDTO)
        {
            var refeicao = await _repository.Buscar(id);

            if (refeicao == null)
            {
                throw new Exception("Refeição não encontrada.");
            }

            refeicao.Nome = refeicaoDTO.Nome;

            await _repository.Atualizar(refeicao);
        }

        public async Task Remover(int id)
        {
            var refeicao = await _repository.Buscar(id);

            if (refeicao == null)
            {
                throw new Exception("Refeição não encontrada.");
            }

            await _repository.Remover(refeicao);
        }
    }
}
