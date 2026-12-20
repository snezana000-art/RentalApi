using Microsoft.AspNetCore.Mvc;
using RentalApi.DTOs;
using RentalApi.Middleware;
using RentalApi.Services;

namespace RentalApi.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class EquipmentController : ControllerBase
{
    private readonly IEquipmentService _service;

    public EquipmentController(IEquipmentService service) => _service = service;

    /// <summary>Получить список оборудования.</summary>
    [HttpGet]
    [ProducesResponseType(typeof(List<EquipmentDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<List<EquipmentDto>>> GetAll()
        => Ok(await _service.GetAllAsync());

    /// <summary>Получить оборудование по ID.</summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(EquipmentDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<EquipmentDto>> GetById(int id)
        => Ok(await _service.GetByIdAsync(id));

    /// <summary>Добавить оборудование.</summary>
    [HttpPost]
    [ProducesResponseType(typeof(EquipmentDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<EquipmentDto>> Create(EquipmentRequestDto dto)
    {
        var created = await _service.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    /// <summary>Изменить оборудование.</summary>
    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(EquipmentDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<EquipmentDto>> Update(int id, EquipmentRequestDto dto)
        => Ok(await _service.UpdateAsync(id, dto));

    /// <summary>Удалить оборудование.</summary>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Delete(int id)
    {
        await _service.DeleteAsync(id);
        return NoContent();
    }
}