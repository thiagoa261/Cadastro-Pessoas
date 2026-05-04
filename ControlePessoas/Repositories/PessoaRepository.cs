using ControlePessoas.Data;
using ControlePessoas.Models;
using ControlePessoas.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ControlePessoas.Repositories;

public class PessoaRepository(AppDbContext context) : IPessoaRepository
{
    public async Task<IEnumerable<Pessoa>> GetAllAsync()
        => await context.Pessoas
            .Include(p => p.Enderecos)
            .OrderBy(p => p.Nome)
            .ToListAsync();

    public async Task<Pessoa?> GetByIdAsync(Guid id)
        => await context.Pessoas
            .Include(p => p.Enderecos)
            .FirstOrDefaultAsync(p => p.Id == id);

    public async Task<Pessoa?> GetByEmailAsync(string email)
        => await context.Pessoas
            .FirstOrDefaultAsync(p => p.Email.ToLower() == email.ToLower());

    public async Task AddAsync(Pessoa pessoa)
        => await context.Pessoas.AddAsync(pessoa);

    public void Update(Pessoa pessoa)
        => context.Pessoas.Update(pessoa);

    public void Delete(Pessoa pessoa)
        => context.Pessoas.Remove(pessoa);

    public async Task SaveAsync()
        => await context.SaveChangesAsync();
}
