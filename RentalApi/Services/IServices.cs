using RentalApi.DTOs;

namespace RentalApi.Services;

public interface ICategoryService
{
    Task<List<CategoryDto>> GetAllAsync();
    Task<CategoryDto> GetByIdAsync(int id);
    Task<CategoryDto> CreateAsync(CategoryRequestDto dto);
    Task<CategoryDto> UpdateAsync(int id, CategoryRequestDto dto);
    Task DeleteAsync(int id);
}

public interface IEquipmentService
{
    Task<List<EquipmentDto>> GetAllAsync();
    Task<EquipmentDto> GetByIdAsync(int id);
    Task<EquipmentDto> CreateAsync(EquipmentRequestDto dto);
    Task<EquipmentDto> UpdateAsync(int id, EquipmentRequestDto dto);
    Task DeleteAsync(int id);
}

public interface ICustomerService
{
    Task<List<CustomerDto>> GetAllAsync();
    Task<CustomerDto> GetByIdAsync(int id);
    Task<CustomerDto> CreateAsync(CustomerRequestDto dto);
    Task<CustomerDto> UpdateAsync(int id, CustomerRequestDto dto);
    Task DeleteAsync(int id);
}

public interface IRentalService
{
    Task<List<RentalDto>> GetAllAsync();
    Task<RentalDto> GetByIdAsync(int id);
    Task<RentalDto> CreateAsync(RentalCreateDto dto);
    Task<RentalDto> UpdateAsync(int id, RentalUpdateDto dto);
    Task DeleteAsync(int id);
}