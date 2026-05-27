using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Sprint3.Models;

[Table("Professores")]
public class Professor
{
    [Key]
    public int Id { get; set; }

    [Required(ErrorMessage = "O nome do professor é obrigatório.")]
    [StringLength(50, MinimumLength = 3, ErrorMessage = "O nome do professor deve ter entre 3 e 50 caracteres.")]
    public string Nome { get; set; } = string.Empty;

    [Required(ErrorMessage = "O e-mail do professor é obrigatório.")]
    [EmailAddress(ErrorMessage = "Informe um e-mail válido.")]
    [StringLength(100, ErrorMessage = "O e-mail deve ter no máximo 100 caracteres.")]
    public string Email { get; set; } = string.Empty;

    public List<Disciplina> Disciplinas { get; set; } = new();
}