using System.ComponentModel.DataAnnotations;

namespace Sprint3.DTOs.Request;

public record ProfessorRequest(
    [Required(ErrorMessage = "O nome do professor é obrigatório.")]
    [StringLength(50, MinimumLength = 3, ErrorMessage = "O nome do professor deve ter entre 3 e 50 caracteres.")]
    string Nome,

    [Required(ErrorMessage = "O e-mail do professor é obrigatório.")]
    [EmailAddress(ErrorMessage = "Informe um e-mail válido.")]
    [StringLength(100, ErrorMessage = "O e-mail deve ter no máximo 100 caracteres.")]
    [RegularExpression(@"^[A-Za-z0-9._%+-]+@gmail\.com$", ErrorMessage = "O e-mail do professor deve terminar em @gmail.com.")]
    string Email
);