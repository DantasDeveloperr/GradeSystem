using GradeSystem.Domain.Entities;

namespace GradeSystem.Application.Repositories;

public interface IAlunoRepository
{
    Task AdicionarAsync(Aluno aluno);

    Task SalvarAsync();

    Task<List<Aluno>> ListarAsync();

    Task<Aluno?> ObterPorIdAsync(Guid id);

    Task<Aluno?> ObterPorIdParaAtualizacaoAsync(Guid id);

    Task ExcluirAsync(Aluno aluno);

    Task<bool> ExisteMatriculaAsync(
    string matricula,
    Guid? ignorarAlunoId = null);
}