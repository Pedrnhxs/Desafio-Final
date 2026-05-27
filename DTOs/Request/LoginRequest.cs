using System.ComponentModel.DataAnnotations;

namespace Sprint3.DTOs.Request;

public record LoginRequest(
    [Required(ErrorMessage = "O e-mail é obrigatório.")]
    [EmailAddress(ErrorMessage = "Informe um e-mail válido.")]
    string Email,

    [Required(ErrorMessage = "A senha é obrigatória.")]
    [StringLength(50, MinimumLength = 6, ErrorMessage = "A senha deve ter pelo menos 6 caracteres.")]
    string Senha
);