using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace ControlePessoas.Models;

[Index(nameof(Email), IsUnique = true)]

public class Pessoa
{
    public Guid Id { get; set; }

    [Required(ErrorMessage = "Nome é obrigatório")]
    [MaxLength(150)]
    public string Nome { get; set; } = string.Empty;

    [Required(ErrorMessage = "Email é obrigatório")]
    [MaxLength(200)]
    [EmailAddress(ErrorMessage = "Email inválido")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Data de nascimento é obrigatória")]
    public DateOnly DataNascimento { get; set; }

    [MaxLength(20)]
    public string? Telefone { get; set; }

    public DateTime CriadoEm { get; set; } = DateTime.UtcNow;

    // Navigation property — não cria coluna no banco; a FK fica em Enderecos.PessoaId
    public ICollection<Endereco> Enderecos { get; set; } = new List<Endereco>();
}
