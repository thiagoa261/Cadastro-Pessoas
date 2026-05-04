using ControlePessoas.Models;

namespace ControlePessoas.Repositories.Interfaces;

public interface IPessoaRepository
{
    Task<IEnumerable<Pessoa>> GetAllAsync();
    Task<Pessoa?> GetByIdAsync(Guid id);
    Task<Pessoa?> GetByEmailAsync(string email);
    Task AddAsync(Pessoa pessoa);
    void Update(Pessoa pessoa);
    void Delete(Pessoa pessoa);
    Task SaveAsync();
}
