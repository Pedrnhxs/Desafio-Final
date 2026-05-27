using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Sprint3.DTOs.Request;
using Sprint3.Services.Interfaces;

namespace Sprint3.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DisciplinaController : ControllerBase
{
    private readonly IDisciplinaService _disciplinaService;

    public DisciplinaController(IDisciplinaService disciplinaService)
    {
        _disciplinaService = disciplinaService;
    }

    /// <summary>Lista todas as disciplinas cadastradas.</summary>
    [HttpGet]
    [Authorize(Roles = "Admin,Professor,Aluno")]
    public async Task<IActionResult> Get()
    {
        var disciplinas = await _disciplinaService.ListarTodas();
        return Ok(disciplinas);
    }

    /// <summary>Busca uma disciplina pelo ID.</summary>
    [HttpGet("{id:int}")]
    [Authorize(Roles = "Admin,Professor,Aluno")]
    public async Task<IActionResult> GetById(int id)
    {
        var disciplina = await _disciplinaService.BuscarPorId(id);
        return disciplina == null ? NotFound(new { mensagem = "Disciplina não encontrada." }) : Ok(disciplina);
    }

    /// <summary>Cadastra uma nova disciplina usando o ID do professor responsável.</summary>
    [HttpPost]
    [Authorize(Roles = "Admin,Professor")]
    public async Task<IActionResult> Post([FromBody] DisciplinaRequest request)
    {
        try
        {
            var novaDisciplina = await _disciplinaService.Criar(request);
            return CreatedAtAction(nameof(GetById), new { id = novaDisciplina.Id }, novaDisciplina);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { mensagem = ex.Message });
        }
    }

    /// <summary>Atualiza uma disciplina usando o ID do professor responsável.</summary>
    [HttpPut("{id:int}")]
    [Authorize(Roles = "Admin,Professor")]
    public async Task<IActionResult> Put(int id, [FromBody] DisciplinaRequest request)
    {
        try
        {
            var atualizado = await _disciplinaService.Atualizar(id, request);
            if (!atualizado) return NotFound(new { mensagem = "Disciplina não encontrada." });

            var disciplinaAtualizada = await _disciplinaService.BuscarPorId(id);
            return Ok(disciplinaAtualizada);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { mensagem = ex.Message });
        }
    }

    /// <summary>Remove uma disciplina pelo ID.</summary>
    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Admin,Professor")]
    public async Task<IActionResult> Delete(int id)
    {
        try
        {
            var deletado = await _disciplinaService.Deletar(id);
            return deletado ? NoContent() : NotFound(new { mensagem = "Disciplina não encontrada." });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { mensagem = ex.Message });
        }
    }
}
