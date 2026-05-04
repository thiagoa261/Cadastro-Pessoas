using System.ComponentModel.DataAnnotations;

namespace ControlePessoas.DTOs;

public class PessoaCreateDto
{
    [Required(ErrorMessage = "Nome é obrigatório")]
    [MaxLength(150, ErrorMessage = "Nome deve ter no máximo 150 caracteres")]
    public string Nome { get; set; } = string.Empty;

    [Required(ErrorMessage = "Email é obrigatório")]
    [MaxLength(200)]
    [EmailAddress(ErrorMessage = "Email inválido")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Data de nascimento é obrigatória")]
    public DateOnly DataNascimento { get; set; }

    [MaxLength(20)]
    public string? Telefone { get; set; }

    public List<EnderecoCreateDto> Enderecos { get; set; } = new();
}
