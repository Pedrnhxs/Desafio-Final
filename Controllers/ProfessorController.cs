using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Sprint3.DTOs.Request;
using Sprint3.Services.Interfaces;

namespace Sprint3.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProfessorController : ControllerBase
{
    private readonly IProfessorService _professorService;

    public ProfessorController(IProfessorService professorService)
    {
        _professorService = professorService;
    }

    /// <summary>Lista todos os professores cadastrados.</summary>
    [HttpGet]
    [Authorize(Roles = "Admin,Professor,Aluno")]
    public async Task<IActionResult> Get()
    {
        var professores = await _professorService.ListarTodos();
        return Ok(professores);
    }

    /// <summary>Busca um professor pelo ID.</summary>
    [HttpGet("{id:int}")]
    [Authorize(Roles = "Admin,Professor,Aluno")]
    public async Task<IActionResult> GetById(int id)
    {
        var professor = await _professorService.BuscarPorId(id);
        return professor == null ? NotFound(new { mensagem = "Professor não encontrado." }) : Ok(professor);
    }

    /// <summary>Busca um professor pelo nome.</summary>
    [HttpGet("nome/{nome}")]
    [Authorize(Roles = "Admin,Professor,Aluno")]
    public async Task<IActionResult> GetByName(string nome)
    {
        var professor = await _professorService.BuscarPorNome(nome);
        return professor == null ? NotFound(new { mensagem = "Professor não encontrado." }) : Ok(professor);
    }

    /// <summary>Cadastra um novo professor.</summary>
    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Post([FromBody] ProfessorRequest request)
    {
        try
        {
            var novoProfessor = await _professorService.Criar(request);
            return CreatedAtAction(nameof(GetById), new { id = novoProfessor.Id }, novoProfessor);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { mensagem = ex.Message });
        }
    }

    /// <summary>Atualiza os dados de um professor.</summary>
    [HttpPut("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Put(int id, [FromBody] ProfessorRequest request)
    {
        try
        {
            var atualizado = await _professorService.Atualizar(id, request);
            if (!atualizado) return NotFound(new { mensagem = "Professor não encontrado." });

            var professorAtualizado = await _professorService.BuscarPorId(id);
            return Ok(professorAtualizado);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { mensagem = ex.Message });
        }
    }

    /// <summary>Remove um professor pelo ID.</summary>
    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int id)
    {
        try
        {
            var deletado = await _professorService.Deletar(id);
            return deletado ? NoContent() : NotFound(new { mensagem = "Professor não encontrado." });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { mensagem = ex.Message });
        }
    }
}
