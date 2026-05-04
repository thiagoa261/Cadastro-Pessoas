using ControlePessoas.DTOs;

namespace ControlePessoas.Services.Interfaces;

public interface IPessoaService
{
    Task<IEnumerable<PessoaResponseDto>> GetAllAsync();
    Task<PessoaResponseDto?> GetByIdAsync(Guid id);
    Task<(bool Success, string? Error, PessoaResponseDto? Data)> CreateAsync(PessoaCreateDto dto);
    Task<(bool Success, string? Error, PessoaResponseDto? Data)> UpdateAsync(Guid id, PessoaUpdateDto dto);
    Task<(bool Success, string? Error)> DeleteAsync(Guid id);
}
