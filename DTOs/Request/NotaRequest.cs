using System.ComponentModel.DataAnnotations;

namespace Sprint3.DTOs.Request;

public record NotaRequest(
    [Required(ErrorMessage = "O valor da nota é obrigatório.")]
    [Range(0, 10, ErrorMessage = "A nota deve estar entre 0 e 10.")]
    double Valor,

    [Required(ErrorMessage = "O ID do aluno é obrigatório.")]
    [Range(1, int.MaxValue, ErrorMessage = "Informe um aluno válido.")]
    int AlunoId,

    [Required(ErrorMessage = "O ID da disciplina é obrigatório.")]
    [Range(1, int.MaxValue, ErrorMessage = "Informe uma disciplina válida.")]
    int DisciplinaId
);
