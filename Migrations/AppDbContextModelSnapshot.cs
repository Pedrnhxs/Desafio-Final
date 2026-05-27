using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Metadata;
using Sprint3.Data;

#nullable disable

namespace Sprint3.Migrations;

[DbContext(typeof(AppDbContext))]
partial class AppDbContextModelSnapshot : ModelSnapshot
{
    protected override void BuildModel(ModelBuilder modelBuilder)
    {
        modelBuilder
            .HasAnnotation("ProductVersion", "9.0.7")
            .HasAnnotation("Relational:MaxIdentifierLength", 64);

        modelBuilder.Entity("Sprint3.Models.Aluno", b =>
        {
            b.Property<int>("Id")
                .ValueGeneratedOnAdd()
                .HasColumnType("int")
                .HasAnnotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn);

            b.Property<string>("Email")
                .IsRequired()
                .HasMaxLength(100)
                .HasColumnType("varchar(100)");

            b.Property<string>("Nome")
                .IsRequired()
                .HasMaxLength(50)
                .HasColumnType("varchar(50)");

            b.HasKey("Id");
            b.HasIndex("Email").IsUnique();
            b.ToTable("Aluno");
        });

        modelBuilder.Entity("Sprint3.Models.Professor", b =>
        {
            b.Property<int>("Id")
                .ValueGeneratedOnAdd()
                .HasColumnType("int")
                .HasAnnotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn);

            b.Property<string>("Email")
                .IsRequired()
                .HasMaxLength(100)
                .HasColumnType("varchar(100)");

            b.Property<string>("Nome")
                .IsRequired()
                .HasMaxLength(50)
                .HasColumnType("varchar(50)");

            b.HasKey("Id");
            b.HasIndex("Email").IsUnique();
            b.ToTable("Professores");
        });

        modelBuilder.Entity("Sprint3.Models.Disciplina", b =>
        {
            b.Property<int>("Id")
                .ValueGeneratedOnAdd()
                .HasColumnType("int")
                .HasAnnotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn);

            b.Property<string>("Nome")
                .IsRequired()
                .HasMaxLength(50)
                .HasColumnType("varchar(50)");

            b.Property<int>("ProfessorId")
                .HasColumnType("int");

            b.HasKey("Id");
            b.HasIndex("ProfessorId");
            b.ToTable("Disciplinas");
        });

        modelBuilder.Entity("Sprint3.Models.Nota", b =>
        {
            b.Property<int>("Id")
                .ValueGeneratedOnAdd()
                .HasColumnType("int")
                .HasAnnotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn);

            b.Property<int>("AlunoId")
                .HasColumnType("int");

            b.Property<int>("DisciplinaId")
                .HasColumnType("int");

            b.Property<double>("Valor")
                .HasColumnType("double");

            b.HasKey("Id");
            b.HasIndex("AlunoId");
            b.HasIndex("DisciplinaId");
            b.ToTable("Notas");
        });

        modelBuilder.Entity("Sprint3.Models.Disciplina", b =>
        {
            b.HasOne("Sprint3.Models.Professor", "Professor")
                .WithMany("Disciplinas")
                .HasForeignKey("ProfessorId")
                .OnDelete(DeleteBehavior.Restrict)
                .IsRequired();

            b.Navigation("Professor");
        });

        modelBuilder.Entity("Sprint3.Models.Nota", b =>
        {
            b.HasOne("Sprint3.Models.Aluno", "Aluno")
                .WithMany("Notas")
                .HasForeignKey("AlunoId")
                .OnDelete(DeleteBehavior.Restrict)
                .IsRequired();

            b.HasOne("Sprint3.Models.Disciplina", "Disciplina")
                .WithMany("Notas")
                .HasForeignKey("DisciplinaId")
                .OnDelete(DeleteBehavior.Restrict)
                .IsRequired();

            b.Navigation("Aluno");
            b.Navigation("Disciplina");
        });

        modelBuilder.Entity("Sprint3.Models.Aluno", b => b.Navigation("Notas"));
        modelBuilder.Entity("Sprint3.Models.Disciplina", b => b.Navigation("Notas"));
        modelBuilder.Entity("Sprint3.Models.Professor", b => b.Navigation("Disciplinas"));
    }
}
