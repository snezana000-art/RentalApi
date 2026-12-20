using RentalApi.DTOs;
using RentalApi.Exceptions;
using RentalApi.Mapping;
using RentalApi.Models;
using RentalApi.Repositories;

namespace RentalApi.Services;

public class CategoryService : ICategoryService
{
    private readonly IUnitOfWork _uow;

    public CategoryService(IUnitOfWork uow) => _uow = uow;

    public async Task<List<CategoryDto>> GetAllAsync()
        => (await _uow.Categories.GetAllAsync()).Select(c => c.ToDto()).ToList();

    public async Task<CategoryDto> GetByIdAsync(int id)
        => (await GetOrThrowAsync(id)).ToDto();

    public async Task<CategoryDto> CreateAsync(CategoryRequestDto dto)
    {
        Validate(dto);

        var category = dto.ToEntity();
        await _uow.Categories.AddAsync(category);
        await _uow.SaveChangesAsync();
        return category.ToDto();
    }

    public async Task<CategoryDto> UpdateAsync(int id, CategoryRequestDto dto)
    {
        var category = await GetOrThrowAsync(id);
        Validate(dto);

        dto.UpdateEntity(category);
        await _uow.SaveChangesAsync();
        return category.ToDto();
    }

    public async Task DeleteAsync(int id)
    {
        var category = await GetOrThrowAsync(id);

        if (await _uow.Categories.HasEquipmentAsync(id))
            throw new ConflictException("Нельзя удалить категорию: в ней есть оборудование.");

        _uow.Categories.Remove(category);
        await _uow.SaveChangesAsync();
    }

    private async Task<Category> GetOrThrowAsync(int id)
        => await _uow.Categories.GetByIdAsync(id)
           ?? throw new NotFoundException($"Категория с ID {id} не найдена.");

    private static void Validate(CategoryRequestDto dto)
    {
        var errors = new ValidationErrors();

        errors.Required("Name", dto.Name);
        if (dto.Name is { Length: > 100 })
            errors.Add("Name", "Название не должно быть длиннее 100 символов.");
        if (dto.Description is { Length: > 500 })
            errors.Add("Description", "Описание не должно быть длиннее 500 символов.");

        errors.ThrowIfAny();
    }
}