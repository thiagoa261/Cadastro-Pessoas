using ControlePessoas.DTOs;
using ControlePessoas.Models;
using ControlePessoas.Repositories.Interfaces;
using ControlePessoas.Services.Interfaces;

namespace ControlePessoas.Services;

public class PessoaService(IPessoaRepository repository) : IPessoaService
{
    public async Task<IEnumerable<PessoaResponseDto>> GetAllAsync()
    {
        var pessoas = await repository.GetAllAsync();
        return pessoas.Select(MapToResponse);
    }

    public async Task<PessoaResponseDto?> GetByIdAsync(Guid id)
    {
        var pessoa = await repository.GetByIdAsync(id);
        return pessoa is null ? null : MapToResponse(pessoa);
    }

    public async Task<(bool Success, string? Error, PessoaResponseDto? Data)> CreateAsync(PessoaCreateDto dto)
    {
        if (!TemIdadeMinima(dto.DataNascimento))
            return (false, "A pessoa deve ter pelo menos 18 anos.", null);

        if (await repository.GetByEmailAsync(dto.Email) is not null)
            return (false, "Este e-mail já está cadastrado.", null);

        var pessoa = new Pessoa
        {
            Nome      = dto.Nome.Trim(),
            Email     = dto.Email.Trim().ToLower(),
            DataNascimento = dto.DataNascimento,
            Telefone  = dto.Telefone?.Trim(),
            Enderecos = dto.Enderecos.Select(MapEnderecoCreate).ToList()
        };

        await repository.AddAsync(pessoa);
        await repository.SaveAsync();
        return (true, null, MapToResponse(pessoa));
    }

    public async Task<(bool Success, string? Error, PessoaResponseDto? Data)> UpdateAsync(Guid id, PessoaUpdateDto dto)
    {
        var pessoa = await repository.GetByIdAsync(id);
        if (pessoa is null)
            return (false, "Pessoa não encontrada.", null);

        if (!TemIdadeMinima(dto.DataNascimento))
            return (false, "A pessoa deve ter pelo menos 18 anos.", null);

        var emailExistente = await repository.GetByEmailAsync(dto.Email);
        if (emailExistente is not null && emailExistente.Id != id)
            return (false, "Este e-mail já está cadastrado.", null);

        pessoa.Nome = dto.Nome.Trim();
        pessoa.Email = dto.Email.Trim().ToLower();
        pessoa.DataNascimento = dto.DataNascimento;
        pessoa.Telefone = dto.Telefone?.Trim();

        var idsRecebidos = dto.Enderecos
            .Where(e => e.Id.HasValue)
            .Select(e => e.Id!.Value)
            .ToHashSet();

        foreach (var rem in pessoa.Enderecos.Where(e => !idsRecebidos.Contains(e.Id)).ToList())
            pessoa.Enderecos.Remove(rem);

        foreach (var endDto in dto.Enderecos)
        {
            if (endDto.Id.HasValue)
            {
                var existente = pessoa.Enderecos.FirstOrDefault(e => e.Id == endDto.Id.Value);
                if (existente is not null) AplicarEnderecoUpdate(existente, endDto);
            }
            else
            {
                pessoa.Enderecos.Add(new Endereco
                {
                    Logradouro = endDto.Logradouro.Trim(),
                    Numero = endDto.Numero.Trim(),
                    Complemento = endDto.Complemento?.Trim(),
                    Bairro = endDto.Bairro.Trim(),
                    Cidade = endDto.Cidade.Trim(),
                    UF = endDto.UF.Trim().ToUpper(),
                    CEP = endDto.CEP.Trim()
                });
            }
        }

        await repository.SaveAsync();
        return (true, null, MapToResponse(pessoa));
    }

    public async Task<(bool Success, string? Error)> DeleteAsync(Guid id)
    {
        var pessoa = await repository.GetByIdAsync(id);
        if (pessoa is null) return (false, "Pessoa não encontrada.");

        repository.Delete(pessoa);

        await repository.SaveAsync();
        return (true, null);
    }

    private static bool TemIdadeMinima(DateOnly dataNascimento)
    {
        var hoje  = DateOnly.FromDateTime(DateTime.Today);
        var idade = hoje.Year - dataNascimento.Year;

        if (dataNascimento > hoje.AddYears(-idade)) idade--;
        return idade >= 18;
    }

    private static int CalcularIdade(DateOnly dataNascimento)
    {
        var hoje  = DateOnly.FromDateTime(DateTime.Today);
        var idade = hoje.Year - dataNascimento.Year;

        if (dataNascimento > hoje.AddYears(-idade)) idade--;
        return idade;
    }

    private static Endereco MapEnderecoCreate(EnderecoCreateDto dto) => new()
    {
        Logradouro = dto.Logradouro.Trim(),
        Numero = dto.Numero.Trim(),
        Complemento = dto.Complemento?.Trim(),
        Bairro = dto.Bairro.Trim(),
        Cidade = dto.Cidade.Trim(),
        UF = dto.UF.Trim().ToUpper(),
        CEP = dto.CEP.Trim()
    };

    private static void AplicarEnderecoUpdate(Endereco endereco, EnderecoUpdateDto dto)
    {
        endereco.Logradouro  = dto.Logradouro.Trim();
        endereco.Numero = dto.Numero.Trim();
        endereco.Complemento = dto.Complemento?.Trim();
        endereco.Bairro = dto.Bairro.Trim();
        endereco.Cidade = dto.Cidade.Trim();
        endereco.UF = dto.UF.Trim().ToUpper();
        endereco.CEP = dto.CEP.Trim();
    }

    private static PessoaResponseDto MapToResponse(Pessoa p) => new()
    {
        Id = p.Id,
        Nome = p.Nome,
        Email = p.Email,
        DataNascimento = p.DataNascimento,
        Telefone = p.Telefone,
        Idade = CalcularIdade(p.DataNascimento),
        CriadoEm = p.CriadoEm,
        Enderecos = p.Enderecos.Select(e => new EnderecoResponseDto
        {
            Id          = e.Id,
            Logradouro  = e.Logradouro,
            Numero      = e.Numero,
            Complemento = e.Complemento,
            Bairro      = e.Bairro,
            Cidade      = e.Cidade,
            UF          = e.UF,
            CEP         = e.CEP
        }).ToList()
    };
}
