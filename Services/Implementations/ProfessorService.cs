using Sprint3.DTOs.Request;
using Sprint3.DTOs.Response;
using Sprint3.Models;
using Sprint3.Repositories.Interfaces;
using Sprint3.Services.Interfaces;

namespace Sprint3.Services.Implementations;

public class ProfessorService : IProfessorService
{
    private readonly IProfessorRepository _professorRepository;

    public ProfessorService(IProfessorRepository professorRepository)
    {
        _professorRepository = professorRepository;
    }

    public async Task<IEnumerable<ProfessorResponse>> ListarTodos()
    {
        var professores = await _professorRepository.ListarTodos();
        return professores.Select(MapearParaResponse);
    }

    public async Task<ProfessorResponse?> BuscarPorId(int id)
    {
        var professor = await _professorRepository.BuscarPorId(id);
        return professor == null ? null : MapearParaResponse(professor);
    }

    public async Task<ProfessorResponse?> BuscarPorNome(string nome)
    {
        var professor = await _professorRepository.BuscarPorNome(nome);
        return professor == null ? null : MapearParaResponse(professor);
    }

    public async Task<ProfessorResponse> Criar(ProfessorRequest request)
    {
        await ValidarEmailDuplicado(request.Email);

        var professor = new Professor
        {
            Nome = request.Nome.Trim(),
            Email = request.Email.Trim()
        };

        await _professorRepository.Adicionar(professor);
        await _professorRepository.SalvarAlteracoes();

        return MapearParaResponse(professor);
    }

    public async Task<bool> Atualizar(int id, ProfessorRequest request)
    {
        var professor = await _professorRepository.BuscarPorId(id);

        if (professor == null)
        {
            return false;
        }

        await ValidarEmailDuplicado(request.Email, id);

        professor.Nome = request.Nome.Trim();
        professor.Email = request.Email.Trim();

        _professorRepository.Atualizar(professor);
        return await _professorRepository.SalvarAlteracoes();
    }

    public async Task<bool> Deletar(int id)
    {
        var professor = await _professorRepository.BuscarPorId(id);

        if (professor == null)
        {
            return false;
        }

        if (professor.Disciplinas.Any())
        {
            throw new InvalidOperationException("Não é possível excluir um professor que possui disciplinas vinculadas.");
        }

        _professorRepository.Deletar(professor);
        return await _professorRepository.SalvarAlteracoes();
    }

    private async Task ValidarEmailDuplicado(string email, int? idIgnorado = null)
    {
        var emailNormalizado = email.Trim();
        var professorComMesmoEmail = await _professorRepository.BuscarPorEmail(emailNormalizado);

        if (professorComMesmoEmail != null && professorComMesmoEmail.Id != idIgnorado)
        {
            throw new InvalidOperationException("Já existe um professor cadastrado com este e-mail.");
        }
    }

    private static ProfessorResponse MapearParaResponse(Professor professor)
    {
        return new ProfessorResponse(
            professor.Id,
            professor.Nome,
            professor.Email,
            professor.Disciplinas?.Select(d => d.Nome).ToList() ?? new List<string>()
        );
    }
}
