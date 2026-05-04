using ControlePessoas.DTOs;
using ControlePessoas.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace ControlePessoas.Controllers;

public class PessoasController(IPessoaService pessoaService) : Controller
{
    [HttpGet]
    public IActionResult Index()
    {
        ViewData["Title"] = "Pessoas";
        return View();
    }

    [HttpGet("Pessoas/list")]
    public async Task<IActionResult> List()
    {
        var pessoas = await pessoaService.GetAllAsync();
        return Ok(pessoas);
    }

    [HttpGet("Pessoas/{id:guid}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var pessoa = await pessoaService.GetByIdAsync(id);
        if (pessoa is null) return NotFound(new { message = "Pessoa não encontrada." });
        
        return Ok(pessoa);
    }

    [HttpPost("Pessoas")]
    public async Task<IActionResult> Create([FromBody] PessoaCreateDto dto)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);

        var (success, error, data) = await pessoaService.CreateAsync(dto);
        return success ? Ok(data) : BadRequest(new { message = error });
    }

    [HttpPut("Pessoas/{id:guid}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] PessoaUpdateDto dto)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);

        var (success, error, data) = await pessoaService.UpdateAsync(id, dto);
        return success ? Ok(data) : BadRequest(new { message = error });
    }

    [HttpDelete("Pessoas/{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var (success, error) = await pessoaService.DeleteAsync(id);
        return success ? Ok() : BadRequest(new { message = error });
    }
}
