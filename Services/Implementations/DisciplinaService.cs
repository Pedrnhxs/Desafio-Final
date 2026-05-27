using Sprint3.DTOs.Request;
using Sprint3.DTOs.Response;
using Sprint3.Models;
using Sprint3.Repositories.Interfaces;
using Sprint3.Services.Interfaces;

namespace Sprint3.Services.Implementations;

public class DisciplinaService : IDisciplinaService
{
    private readonly IDisciplinaRepository _disciplinaRepository;
    private readonly IProfessorRepository _professorRepository;

    public DisciplinaService(IDisciplinaRepository disciplinaRepository, IProfessorRepository professorRepository)
    {
        _disciplinaRepository = disciplinaRepository;
        _professorRepository = professorRepository;
    }

    public async Task<IEnumerable<DisciplinaResponse>> ListarTodas()
    {
        var disciplinas = await _disciplinaRepository.ListarTodas();
        return disciplinas.Select(MapearParaResponse);
    }

    public async Task<DisciplinaResponse?> BuscarPorId(int id)
    {
        var disciplina = await _disciplinaRepository.BuscarPorId(id);
        return disciplina == null ? null : MapearParaResponse(disciplina);
    }

    public async Task<DisciplinaResponse> Criar(DisciplinaRequest request)
    {
        var professor = await _professorRepository.BuscarPorId(request.ProfessorId);
        if (professor == null)
        {
            throw new InvalidOperationException("Professor não encontrado.");
        }

        var disciplina = new Disciplina
        {
            Nome = request.Nome.Trim(),
            ProfessorId = professor.Id,
            Professor = professor
        };

        await _disciplinaRepository.Adicionar(disciplina);
        await _disciplinaRepository.SalvarAlteracoes();

        return MapearParaResponse(disciplina);
    }

    public async Task<bool> Atualizar(int id, DisciplinaRequest request)
    {
        var disciplinaExistente = await _disciplinaRepository.BuscarPorId(id);
        if (disciplinaExistente == null)
        {
            return false;
        }

        var professor = await _professorRepository.BuscarPorId(request.ProfessorId);
        if (professor == null)
        {
            throw new InvalidOperationException("Professor não encontrado.");
        }

        disciplinaExistente.Nome = request.Nome.Trim();
        disciplinaExistente.ProfessorId = professor.Id;
        disciplinaExistente.Professor = professor;

        _disciplinaRepository.Atualizar(disciplinaExistente);
        return await _disciplinaRepository.SalvarAlteracoes();
    }

    public async Task<bool> Deletar(int id)
    {
        var disciplina = await _disciplinaRepository.BuscarPorId(id);
        if (disciplina == null)
        {
            return false;
        }

        if (disciplina.Notas.Any())
        {
            throw new InvalidOperationException("Não é possível excluir uma disciplina que possui notas cadastradas.");
        }

        _disciplinaRepository.Deletar(id);
        return await _disciplinaRepository.SalvarAlteracoes();
    }

    private static DisciplinaResponse MapearParaResponse(Disciplina disciplina)
    {
        return new DisciplinaResponse(
            disciplina.Id,
            disciplina.Nome,
            disciplina.ProfessorId,
            disciplina.Professor?.Nome ?? "Sem professor"
        );
    }
}
