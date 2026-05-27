using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Sprint3.DTOs.Request;
using Sprint3.Services.Interfaces;

namespace Sprint3.Controllers;

[ApiController]
[Route("api/[controller]")]
public class NotaController : ControllerBase
{
    private readonly INotaService _notaService;

    public NotaController(INotaService notaService)
    {
        _notaService = notaService;
    }

    /// <summary>Lista todas as notas cadastradas.</summary>
    [HttpGet]
    [Authorize(Roles = "Admin,Professor,Aluno")]
    public async Task<IActionResult> Get()
    {
        var notas = await _notaService.ListarTodas();
        return Ok(notas);
    }

    /// <summary>Busca uma nota pelo ID.</summary>
    [HttpGet("{id:int}")]
    [Authorize(Roles = "Admin,Professor,Aluno")]
    public async Task<IActionResult> GetById(int id)
    {
        var nota = await _notaService.BuscarPorId(id);
        return nota == null ? NotFound(new { mensagem = "Nota não encontrada." }) : Ok(nota);
    }

    /// <summary>Lista as notas de um aluno específico.</summary>
    [HttpGet("aluno/{alunoId:int}")]
    [Authorize(Roles = "Admin,Professor,Aluno")]
    public async Task<IActionResult> GetByAluno(int alunoId)
    {
        var notas = await _notaService.ListarPorAluno(alunoId);
        return notas.Any() ? Ok(notas) : NotFound(new { mensagem = "Nenhuma nota encontrada para esse aluno." });
    }

    /// <summary>Cadastra uma nova nota usando IDs de aluno e disciplina.</summary>
    [HttpPost]
    [Authorize(Roles = "Admin,Professor")]
    public async Task<IActionResult> Post([FromBody] NotaRequest request)
    {
        try
        {
            var novaNota = await _notaService.Criar(request);
            return CreatedAtAction(nameof(GetById), new { id = novaNota?.Id }, novaNota);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { mensagem = ex.Message });
        }
    }

    /// <summary>Atualiza uma nota usando IDs de aluno e disciplina.</summary>
    [HttpPut("{id:int}")]
    [Authorize(Roles = "Admin,Professor")]
    public async Task<IActionResult> Put(int id, [FromBody] NotaRequest request)
    {
        try
        {
            var atualizado = await _notaService.Atualizar(id, request);
            if (!atualizado) return NotFound(new { mensagem = "Nota não encontrada." });

            var notaAtualizada = await _notaService.BuscarPorId(id);
            return Ok(notaAtualizada);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { mensagem = ex.Message });
        }
    }

    /// <summary>Remove uma nota pelo ID.</summary>
    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Admin,Professor")]
    public async Task<IActionResult> Delete(int id)
    {
        var deletado = await _notaService.Deletar(id);
        return deletado ? NoContent() : NotFound(new { mensagem = "Nota não encontrada." });
    }
}
