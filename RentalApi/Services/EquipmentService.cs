using RentalApi.DTOs;
using RentalApi.Exceptions;
using RentalApi.Mapping;
using RentalApi.Models;
using RentalApi.Repositories;

namespace RentalApi.Services;

public class EquipmentService : IEquipmentService
{
    private readonly IUnitOfWork _uow;

    public EquipmentService(IUnitOfWork uow) => _uow = uow;

    public async Task<List<EquipmentDto>> GetAllAsync()
        => (await _uow.Equipment.GetAllAsync()).Select(e => e.ToDto()).ToList();

    public async Task<EquipmentDto> GetByIdAsync(int id)
        => (await GetOrThrowAsync(id)).ToDto();

    public async Task<EquipmentDto> CreateAsync(EquipmentRequestDto dto)
    {
        var category = await ValidateAsync(dto);

        var equipment = dto.ToEntity();
        equipment.Category = category;

        await _uow.Equipment.AddAsync(equipment);
        await _uow.SaveChangesAsync();
        return equipment.ToDto();
    }

    public async Task<EquipmentDto> UpdateAsync(int id, EquipmentRequestDto dto)
    {
        var equipment = await GetOrThrowAsync(id);
        var category = await ValidateAsync(dto);

        dto.UpdateEntity(equipment);
        equipment.Category = category;

        await _uow.SaveChangesAsync();
        return equipment.ToDto();
    }

    public async Task DeleteAsync(int id)
    {
        var equipment = await GetOrThrowAsync(id);

        if (await _uow.Equipment.HasRentalsAsync(id))
            throw new ConflictException("Нельзя удалить оборудование: по нему есть аренды.");

        _uow.Equipment.Remove(equipment);
        await _uow.SaveChangesAsync();
    }

    private async Task<Equipment> GetOrThrowAsync(int id)
        => await _uow.Equipment.GetByIdAsync(id)
           ?? throw new NotFoundException($"Оборудование с ID {id} не найдено.");

    private async Task<Category?> ValidateAsync(EquipmentRequestDto dto)
    {
        var errors = new ValidationErrors();

        errors.Required("Name", dto.Name);
        if (dto.Name is { Length: > 150 })
            errors.Add("Name", "Название не должно быть длиннее 150 символов.");
        if (dto.Brand is { Length: > 100 })
            errors.Add("Brand", "Бренд не должен быть длиннее 100 символов.");
        if (dto.Description is { Length: > 500 })
            errors.Add("Description", "Описание не должно быть длиннее 500 символов.");
        if (dto.PricePerDay <= 0)
            errors.Add("PricePerDay", "Цена в сутки должна быть больше нуля.");
        if (dto.Deposit < 0)
            errors.Add("Deposit", "Залог не может быть отрицательным.");

        Category? category = null;
        if (dto.CategoryId <= 0)
            errors.Add("CategoryId", "Укажите категорию.");
        else
        {
            category = await _uow.Categories.GetByIdAsync(dto.CategoryId);
            if (category is null)
                errors.Add("CategoryId", $"Категория с ID {dto.CategoryId} не найдена.");
        }

        errors.ThrowIfAny();
        return category;
    }
}