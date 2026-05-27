using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Sprint3.Models;

[Table("Disciplinas")]
public class Disciplina
{
    [Key]
    public int Id { get; set; }

    [Required(ErrorMessage = "O nome da disciplina é obrigatório.")]
    [StringLength(50, MinimumLength = 3, ErrorMessage = "O nome da disciplina deve ter entre 3 e 50 caracteres.")]
    public string Nome { get; set; } = string.Empty;

    [Required(ErrorMessage = "O professor é obrigatório.")]
    public int ProfessorId { get; set; }

    [ForeignKey("ProfessorId")]
    public Professor? Professor { get; set; }

    public List<Nota> Notas { get; set; } = new();
}