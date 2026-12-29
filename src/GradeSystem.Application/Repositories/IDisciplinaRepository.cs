using GradeSystem.Domain.Entities;

namespace GradeSystem.Application.Repositories;

public interface IDisciplinaRepository
{
    Task AdicionarAsync(Disciplina disciplina);

    Task<List<Disciplina>> ListarAsync();

    Task<Disciplina?> ObterPorIdAsync(Guid id);

    Task<Disciplina?> ObterPorIdParaAtualizacaoAsync(Guid id);

    Task ExcluirAsync(Disciplina disciplina);

    Task SalvarAsync();
}