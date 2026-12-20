using RentalApi.DTOs;
using RentalApi.Exceptions;
using RentalApi.Mapping;
using RentalApi.Models;
using RentalApi.Repositories;

namespace RentalApi.Services;

public class CustomerService : ICustomerService
{
    private readonly IUnitOfWork _uow;

    public CustomerService(IUnitOfWork uow) => _uow = uow;

    public async Task<List<CustomerDto>> GetAllAsync()
        => (await _uow.Customers.GetAllAsync()).Select(c => c.ToDto()).ToList();

    public async Task<CustomerDto> GetByIdAsync(int id)
        => (await GetOrThrowAsync(id)).ToDto();

    public async Task<CustomerDto> CreateAsync(CustomerRequestDto dto)
    {
        await ValidateAsync(dto, null);

        var customer = dto.ToEntity();
        await _uow.Customers.AddAsync(customer);
        await _uow.SaveChangesAsync();
        return customer.ToDto();
    }

    public async Task<CustomerDto> UpdateAsync(int id, CustomerRequestDto dto)
    {
        var customer = await GetOrThrowAsync(id);
        await ValidateAsync(dto, id);

        dto.UpdateEntity(customer);
        await _uow.SaveChangesAsync();
        return customer.ToDto();
    }

    public async Task DeleteAsync(int id)
    {
        var customer = await GetOrThrowAsync(id);

        if (await _uow.Customers.HasRentalsAsync(id))
            throw new ConflictException("Нельзя удалить клиента: у него есть аренды.");

        _uow.Customers.Remove(customer);
        await _uow.SaveChangesAsync();
    }

    private async Task<Customer> GetOrThrowAsync(int id)
        => await _uow.Customers.GetByIdAsync(id)
           ?? throw new NotFoundException($"Клиент с ID {id} не найден.");

    private async Task ValidateAsync(CustomerRequestDto dto, int? currentId)
    {
        var errors = new ValidationErrors();

        errors.Required("FullName", dto.FullName);
        if (dto.FullName is { Length: > 150 })
            errors.Add("FullName", "ФИО не должно быть длиннее 150 символов.");
        if (dto.Organization is { Length: > 150 })
            errors.Add("Organization", "Название организации не должно быть длиннее 150 символов.");

        errors.Required("Phone", dto.Phone);
        if (dto.Phone is { Length: > 30 })
            errors.Add("Phone", "Телефон не должен быть длиннее 30 символов.");

        errors.Required("Email", dto.Email);
        if (!string.IsNullOrWhiteSpace(dto.Email))
        {
            var email = dto.Email.Trim();
            if (!email.Contains('@') || !email.Contains('.') || email.Length > 150)
                errors.Add("Email", "Некорректный адрес электронной почты.");
            else if (await _uow.Customers.EmailExistsAsync(email, currentId))
                errors.Add("Email", "Клиент с таким email уже существует.");
        }

        errors.ThrowIfAny();
    }
}