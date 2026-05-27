using System.ComponentModel.DataAnnotations;

namespace Sprint3.DTOs.Request;

public record DisciplinaRequest(
    [Required(ErrorMessage = "O nome da disciplina é obrigatório.")]
    [StringLength(50, MinimumLength = 3, ErrorMessage = "O nome da disciplina deve ter entre 3 e 50 caracteres.")]
    string Nome,

    [Required(ErrorMessage = "O ID do professor é obrigatório.")]
    [Range(1, int.MaxValue, ErrorMessage = "Informe um professor válido.")]
    int ProfessorId
);
