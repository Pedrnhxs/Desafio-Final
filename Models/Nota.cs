using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Sprint3.Models;

[Table("Notas")]
public class Nota
{
    [Key]
    public int Id { get; set; }

    [Required(ErrorMessage = "O valor da nota é obrigatório.")]
    [Range(0, 10, ErrorMessage = "A nota deve estar entre 0 e 10.")]
    public double Valor { get; set; }

    [Required(ErrorMessage = "O aluno é obrigatório.")]
    public int AlunoId { get; set; }

    [ForeignKey("AlunoId")]
    public Aluno? Aluno { get; set; }

    [Required(ErrorMessage = "A disciplina é obrigatória.")]
    public int DisciplinaId { get; set; }

    [ForeignKey("DisciplinaId")]
    public Disciplina? Disciplina { get; set; }
}