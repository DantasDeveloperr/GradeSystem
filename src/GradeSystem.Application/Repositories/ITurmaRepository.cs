
using GradeSystem.Domain.Entities;

namespace GradeSystem.Application.Repositories;

public interface ITurmaRepository
{
    Task AdicionarAsync(Turma turma);

    Task SalvarAsync();

    Task<List<Turma>> ListarAsync();

    Task<Turma?> ObterPorIdAsync(Guid id);

    Task<Turma?> ObterPorIdParaAtualizacaoAsync(Guid id);

    Task ExcluirAsync(Turma turma);
}
