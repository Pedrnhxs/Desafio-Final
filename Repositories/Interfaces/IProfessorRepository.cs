using Sprint3.Models;

namespace Sprint3.Repositories.Interfaces;

public interface IProfessorRepository
{
    Task<IEnumerable<Professor>> ListarTodos();
    Task<Professor?> BuscarPorId(int id);
    Task<Professor?> BuscarPorNome(string nome);
    Task<Professor?> BuscarPorEmail(string email);
    Task Adicionar(Professor professor);
    void Atualizar(Professor professor);
    void Deletar(Professor professor);
    Task<bool> SalvarAlteracoes();
}
