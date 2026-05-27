using Microsoft.EntityFrameworkCore;
using Sprint3.Data;
using Sprint3.Models;
using Sprint3.Repositories.Interfaces;

namespace Sprint3.Repositories.Implementations;

public class AlunoRepository : IAlunoRepository
{
    private readonly AppDbContext _context;

    public AlunoRepository(AppDbContext context) => _context = context;

    public async Task<IEnumerable<Aluno>> ListarTodos()
    {
        return await _context.Alunos
            .Include(a => a.Notas)
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task<Aluno?> BuscarPorId(int id)
    {
        return await _context.Alunos
            .Include(a => a.Notas)
            .FirstOrDefaultAsync(a => a.Id == id);
    }

    public async Task<IEnumerable<Aluno>> BuscarPorNome(string nome)
    {
        return await _context.Alunos
            .Include(a => a.Notas)
            .Where(a => a.Nome.Contains(nome))
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task<Aluno?> BuscarPorEmail(string email)
    {
        return await _context.Alunos
            .AsNoTracking()
            .FirstOrDefaultAsync(a => a.Email.ToLower() == email.ToLower());
    }

    public async Task Adicionar(Aluno aluno) => await _context.Alunos.AddAsync(aluno);

    public void Atualizar(Aluno aluno) => _context.Alunos.Update(aluno);

    public void Deletar(Aluno aluno) => _context.Alunos.Remove(aluno);

    public async Task<bool> SalvarAlteracoes() => await _context.SaveChangesAsync() > 0;
}
