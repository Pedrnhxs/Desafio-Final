using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Sprint3.DTOs.Request;
using Sprint3.Services.Interfaces;

namespace Sprint3.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AlunoController : ControllerBase
{
    private readonly IAlunoService _alunoService;

    public AlunoController(IAlunoService alunoService)
    {
        _alunoService = alunoService;
    }

    /// <summary>Lista todos os alunos cadastrados.</summary>
    [HttpGet]
    [Authorize(Roles = "Admin,Professor,Aluno")]
    public async Task<IActionResult> Get()
    {
        var alunos = await _alunoService.ListarTodos();
        return Ok(alunos);
    }

    /// <summary>Busca um aluno pelo ID.</summary>
    [HttpGet("{id:int}")]
    [Authorize(Roles = "Admin,Professor,Aluno")]
    public async Task<IActionResult> GetById(int id)
    {
        var aluno = await _alunoService.BuscarPorId(id);
        return aluno == null ? NotFound(new { mensagem = "Aluno não encontrado." }) : Ok(aluno);
    }

    /// <summary>Busca alunos pelo nome.</summary>
    [HttpGet("nome/{nome}")]
    [Authorize(Roles = "Admin,Professor,Aluno")]
    public async Task<IActionResult> GetByName(string nome)
    {
        var alunos = await _alunoService.BuscarPorNome(nome);
        return alunos.Any() ? Ok(alunos) : NotFound(new { mensagem = "Nenhum aluno encontrado com esse nome." });
    }

    /// <summary>Cadastra um novo aluno.</summary>
    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Post([FromBody] AlunoRequest request)
    {
        try
        {
            var novoAluno = await _alunoService.Criar(request);
            return CreatedAtAction(nameof(GetById), new { id = novoAluno.Id }, novoAluno);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { mensagem = ex.Message });
        }
    }

    /// <summary>Atualiza os dados de um aluno.</summary>
    [HttpPut("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Put(int id, [FromBody] AlunoRequest request)
    {
        try
        {
            var atualizado = await _alunoService.Atualizar(id, request);
            if (!atualizado) return NotFound(new { mensagem = "Aluno não encontrado." });

            var alunoAtualizado = await _alunoService.BuscarPorId(id);
            return Ok(alunoAtualizado);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { mensagem = ex.Message });
        }
    }

    /// <summary>Remove um aluno pelo ID.</summary>
    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int id)
    {
        try
        {
            var deletado = await _alunoService.Deletar(id);
            return deletado ? NoContent() : NotFound(new { mensagem = "Aluno não encontrado." });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { mensagem = ex.Message });
        }
    }
}
