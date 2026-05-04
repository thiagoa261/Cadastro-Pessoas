namespace ControlePessoas.DTOs;

public class PessoaResponseDto
{
    public Guid Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public DateOnly DataNascimento { get; set; }
    public string? Telefone { get; set; }
    public int Idade { get; set; }
    public DateTime CriadoEm { get; set; }
    public List<EnderecoResponseDto> Enderecos { get; set; } = new();
}
