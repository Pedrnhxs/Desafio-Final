using Microsoft.EntityFrameworkCore;
using Sprint3.Models;

namespace Sprint3.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Aluno> Alunos { get; set; }
    public DbSet<Professor> Professores { get; set; }
    public DbSet<Nota> Notas { get; set; }
    public DbSet<Disciplina> Disciplinas { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Aluno>(entity =>
        {
            entity.HasIndex(a => a.Email).IsUnique();
            entity.Property(a => a.Nome).HasMaxLength(50).IsRequired();
            entity.Property(a => a.Email).HasMaxLength(100).IsRequired();
        });

        modelBuilder.Entity<Professor>(entity =>
        {
            entity.HasIndex(p => p.Email).IsUnique();
            entity.Property(p => p.Nome).HasMaxLength(50).IsRequired();
            entity.Property(p => p.Email).HasMaxLength(100).IsRequired();
        });

        modelBuilder.Entity<Disciplina>(entity =>
        {
            entity.Property(d => d.Nome).HasMaxLength(50).IsRequired();

            entity.HasOne(d => d.Professor)
                .WithMany(p => p.Disciplinas)
                .HasForeignKey(d => d.ProfessorId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Nota>(entity =>
        {
            entity.Property(n => n.Valor).IsRequired();

            entity.HasOne(n => n.Aluno)
                .WithMany(a => a.Notas)
                .HasForeignKey(n => n.AlunoId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(n => n.Disciplina)
                .WithMany(d => d.Notas)
                .HasForeignKey(n => n.DisciplinaId)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }
}
