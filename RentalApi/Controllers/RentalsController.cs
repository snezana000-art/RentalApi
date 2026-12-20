using Microsoft.AspNetCore.Mvc;
using RentalApi.DTOs;
using RentalApi.Middleware;
using RentalApi.Services;

namespace RentalApi.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class RentalsController : ControllerBase
{
    private readonly IRentalService _service;

    public RentalsController(IRentalService service) => _service = service;

    /// <summary>Получить список аренд.</summary>
    [HttpGet]
    [ProducesResponseType(typeof(List<RentalDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<List<RentalDto>>> GetAll()
        => Ok(await _service.GetAllAsync());

    /// <summary>Получить аренду по ID.</summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(RentalDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<RentalDto>> GetById(int id)
        => Ok(await _service.GetByIdAsync(id));

    /// <summary>Оформить аренду.</summary>
    [HttpPost]
    [ProducesResponseType(typeof(RentalDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<RentalDto>> Create(RentalCreateDto dto)
    {
        var created = await _service.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    /// <summary>Изменить аренду (даты, цель, статус, настройка).</summary>
    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(RentalDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<RentalDto>> Update(int id, RentalUpdateDto dto)
        => Ok(await _service.UpdateAsync(id, dto));

    /// <summary>Удалить аренду.</summary>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id)
    {
        await _service.DeleteAsync(id);
        return NoContent();
    }
}