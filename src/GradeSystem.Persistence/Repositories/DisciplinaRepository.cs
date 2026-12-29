using GradeSystem.Application.Repositories;
using GradeSystem.Domain.Entities;
using GradeSystem.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace GradeSystem.Persistence.Repositories;

public class DisciplinaRepository : IDisciplinaRepository
{
    private readonly GradeSystemDbContext _context;

    public DisciplinaRepository(GradeSystemDbContext context)
    {
        _context = context;
    }

    public async Task AdicionarAsync(Disciplina disciplina)
    {
        await _context.Disciplinas.AddAsync(disciplina);
    }

    public async Task<List<Disciplina>> ListarAsync()
    {
        return await _context.Disciplinas
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task<Disciplina?> ObterPorIdAsync(Guid id)
    {
        return await _context.Disciplinas
            .AsNoTracking()
            .FirstOrDefaultAsync(d => d.Id == id);
    }

    public async Task<Disciplina?> ObterPorIdParaAtualizacaoAsync(Guid id)
    {
        return await _context.Disciplinas
            .FirstOrDefaultAsync(d => d.Id == id);
    }

    public Task ExcluirAsync(Disciplina disciplina)
    {
        _context.Disciplinas.Remove(disciplina);
        return Task.CompletedTask;
    }

    public async Task SalvarAsync()
    {
        await _context.SaveChangesAsync();
    }
}