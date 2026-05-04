using ControlePessoas.Models;
using Microsoft.EntityFrameworkCore;

namespace ControlePessoas.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Pessoa> Pessoas { get; set; }
    public DbSet<Endereco> Enderecos { get; set; }
}
