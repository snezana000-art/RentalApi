using RentalApi.DTOs;
using RentalApi.Exceptions;
using RentalApi.Mapping;
using RentalApi.Models;
using RentalApi.Repositories;

namespace RentalApi.Services;

public class RentalService : IRentalService
{
    private readonly IUnitOfWork _uow;

    public RentalService(IUnitOfWork uow) => _uow = uow;

    public async Task<List<RentalDto>> GetAllAsync()
        => (await _uow.Rentals.GetAllAsync()).Select(r => r.ToDto()).ToList();

    public async Task<RentalDto> GetByIdAsync(int id)
        => (await GetOrThrowAsync(id)).ToDto();

    public async Task<RentalDto> CreateAsync(RentalCreateDto dto)
    {
        var errors = new ValidationErrors();

        Equipment? equipment = null;
        if (dto.EquipmentId <= 0)
            errors.Add("EquipmentId", "Укажите оборудование.");
        else
        {
            equipment = await _uow.Equipment.GetByIdAsync(dto.EquipmentId);
            if (equipment is null)
                errors.Add("EquipmentId", $"Оборудование с ID {dto.EquipmentId} не найдено.");
            else if (!equipment.IsAvailable)
                errors.Add("EquipmentId", "Оборудование сейчас недоступно для аренды.");
        }

        Customer? customer = null;
        if (dto.CustomerId <= 0)
            errors.Add("CustomerId", "Укажите клиента.");
        else
        {
            customer = await _uow.Customers.GetByIdAsync(dto.CustomerId);
            if (customer is null)
                errors.Add("CustomerId", $"Клиент с ID {dto.CustomerId} не найден.");
        }

        var purpose = ParsePurpose(dto.Purpose, errors);
        ValidateDates(dto.StartDate, dto.EndDate, errors);
        ValidateSetup(dto.SetupPrice, errors);
        errors.ThrowIfAny();

        var setupPrice = dto.NeedsSetup ? dto.SetupPrice : 0m;
        var rental = new Rental
        {
            EquipmentId = equipment!.Id,
            Equipment = equipment,
            CustomerId = customer!.Id,
            Customer = customer,
            StartDate = dto.StartDate,
            EndDate = dto.EndDate,
            Purpose = purpose,
            Status = RentalStatus.Active,
            NeedsSetup = dto.NeedsSetup,
            SetupPrice = setupPrice,
            TotalPrice = CalculateTotal(equipment.PricePerDay, dto.StartDate, dto.EndDate, setupPrice)
        };

        equipment.IsAvailable = false;

        await _uow.Rentals.AddAsync(rental);
        await _uow.SaveChangesAsync();
        return rental.ToDto();
    }

    public async Task<RentalDto> UpdateAsync(int id, RentalUpdateDto dto)
    {
        var rental = await GetOrThrowAsync(id);

        var errors = new ValidationErrors();
        var purpose = ParsePurpose(dto.Purpose, errors);
        var status = ParseStatus(dto.Status, errors);
        ValidateDates(dto.StartDate, dto.EndDate, errors);
        ValidateSetup(dto.SetupPrice, errors);
        errors.ThrowIfAny();

        var setupPrice = dto.NeedsSetup ? dto.SetupPrice : 0m;

        rental.StartDate = dto.StartDate;
        rental.EndDate = dto.EndDate;
        rental.Purpose = purpose;
        rental.Status = status;
        rental.NeedsSetup = dto.NeedsSetup;
        rental.SetupPrice = setupPrice;
        rental.TotalPrice = CalculateTotal(rental.Equipment!.PricePerDay, dto.StartDate, dto.EndDate, setupPrice);

        rental.Equipment.IsAvailable = status != RentalStatus.Active;

        await _uow.SaveChangesAsync();
        return rental.ToDto();
    }

    public async Task DeleteAsync(int id)
    {
        var rental = await GetOrThrowAsync(id);

        if (rental.Status == RentalStatus.Active && rental.Equipment is not null)
            rental.Equipment.IsAvailable = true;

        _uow.Rentals.Remove(rental);
        await _uow.SaveChangesAsync();
    }

    private async Task<Rental> GetOrThrowAsync(int id)
        => await _uow.Rentals.GetByIdAsync(id)
           ?? throw new NotFoundException($"Аренда с ID {id} не найдена.");
private static decimal CalculateTotal(decimal pricePerDay, DateTime start, DateTime end, decimal setupPrice)
    {
        var days = (int)Math.Ceiling((end - start).TotalDays);
        return days * pricePerDay + setupPrice;
    }

    private static void ValidateDates(DateTime start, DateTime end, ValidationErrors errors)
    {
        if (start == default)
            errors.Add("StartDate", "Укажите дату начала аренды.");
        if (end == default)
            errors.Add("EndDate", "Укажите дату окончания аренды.");
        if (start != default && end != default && end <= start)
            errors.Add("EndDate", "Дата окончания должна быть позже даты начала.");
    }

    private static void ValidateSetup(decimal setupPrice, ValidationErrors errors)
    {
        if (setupPrice < 0)
            errors.Add("SetupPrice", "Стоимость настройки не может быть отрицательной.");
    }

    private static RentalPurpose ParsePurpose(string? value, ValidationErrors errors)
    {
        if (Enum.TryParse<RentalPurpose>(value, true, out var purpose) && Enum.IsDefined(purpose))
            return purpose;

        errors.Add("Purpose", "Допустимые значения: Event, Filming, Rehearsal.");
        return default;
    }

    private static RentalStatus ParseStatus(string? value, ValidationErrors errors)
    {
        if (Enum.TryParse<RentalStatus>(value, true, out var status) && Enum.IsDefined(status))
            return status;

        errors.Add("Status", "Допустимые значения: Active, Completed, Cancelled.");
        return default;
    }
}