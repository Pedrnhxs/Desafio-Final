using Sprint3.DTOs.Request;
using Sprint3.DTOs.Response;
using Sprint3.Models;
using Sprint3.Repositories.Interfaces;
using Sprint3.Services.Interfaces;

namespace Sprint3.Services.Implementations;

public class AlunoService : IAlunoService
{
    private readonly IAlunoRepository _alunoRepository;

    public AlunoService(IAlunoRepository alunoRepository)
    {
        _alunoRepository = alunoRepository;
    }

    public async Task<IEnumerable<AlunoResponse>> ListarTodos()
    {
        var alunos = await _alunoRepository.ListarTodos();
        return alunos.Select(MapearParaResponse);
    }

    public async Task<AlunoResponse?> BuscarPorId(int id)
    {
        var aluno = await _alunoRepository.BuscarPorId(id);
        return aluno == null ? null : MapearParaResponse(aluno);
    }

    public async Task<IEnumerable<AlunoResponse>> BuscarPorNome(string nome)
    {
        var alunos = await _alunoRepository.BuscarPorNome(nome);
        return alunos.Select(MapearParaResponse);
    }

    public async Task<AlunoResponse> Criar(AlunoRequest request)
    {
        await ValidarEmailDuplicado(request.Email);

        var aluno = new Aluno
        {
            Nome = request.Nome.Trim(),
            Email = request.Email.Trim()
        };

        await _alunoRepository.Adicionar(aluno);
        await _alunoRepository.SalvarAlteracoes();

        return MapearParaResponse(aluno);
    }

    public async Task<bool> Atualizar(int id, AlunoRequest request)
    {
        var alunoExistente = await _alunoRepository.BuscarPorId(id);

        if (alunoExistente == null)
        {
            return false;
        }

        await ValidarEmailDuplicado(request.Email, id);

        alunoExistente.Nome = request.Nome.Trim();
        alunoExistente.Email = request.Email.Trim();

        _alunoRepository.Atualizar(alunoExistente);
        return await _alunoRepository.SalvarAlteracoes();
    }

    public async Task<bool> Deletar(int id)
    {
        var aluno = await _alunoRepository.BuscarPorId(id);

        if (aluno == null)
        {
            return false;
        }

        if (aluno.Notas.Any())
        {
            throw new InvalidOperationException("Não é possível excluir um aluno que possui notas cadastradas.");
        }

        _alunoRepository.Deletar(aluno);
        return await _alunoRepository.SalvarAlteracoes();
    }

    private async Task ValidarEmailDuplicado(string email, int? idIgnorado = null)
    {
        var emailNormalizado = email.Trim();
        var alunoComMesmoEmail = await _alunoRepository.BuscarPorEmail(emailNormalizado);

        if (alunoComMesmoEmail != null && alunoComMesmoEmail.Id != idIgnorado)
        {
            throw new InvalidOperationException("Já existe um aluno cadastrado com este e-mail.");
        }
    }

    private static AlunoResponse MapearParaResponse(Aluno aluno)
    {
        var listaDeNotas = aluno.Notas?.Select(n => n.Valor).ToList() ?? new List<double>();

        var media = listaDeNotas.Any()
            ? Math.Round(listaDeNotas.Average(), 2)
            : 0;

        var situacao = media >= 7.0
            ? "Aprovado"
            : listaDeNotas.Any()
                ? "Reprovado"
                : "Sem Notas";

        return new AlunoResponse(aluno.Id, aluno.Nome, aluno.Email, listaDeNotas, media, situacao);
    }
}
