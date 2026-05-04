using System.ComponentModel.DataAnnotations;

namespace ControlePessoas.DTOs;

public class EnderecoUpdateDto
{
    // null = novo endereço; com valor = atualizar existente
    public Guid? Id { get; set; }

    [Required(ErrorMessage = "Logradouro é obrigatório")]
    [MaxLength(200)]
    public string Logradouro { get; set; } = string.Empty;

    [Required(ErrorMessage = "Número é obrigatório")]
    [MaxLength(10)]
    public string Numero { get; set; } = string.Empty;

    [MaxLength(200)]
    public string? Complemento { get; set; }

    [Required(ErrorMessage = "Bairro é obrigatório")]
    [MaxLength(100)]
    public string Bairro { get; set; } = string.Empty;

    [Required(ErrorMessage = "Cidade é obrigatória")]
    [MaxLength(100)]
    public string Cidade { get; set; } = string.Empty;

    [Required(ErrorMessage = "UF é obrigatória")]
    [MaxLength(2), MinLength(2, ErrorMessage = "UF deve ter 2 caracteres")]
    public string UF { get; set; } = string.Empty;

    [Required(ErrorMessage = "CEP é obrigatório")]
    [MaxLength(9)]
    public string CEP { get; set; } = string.Empty;
}
