namespace RentalApi.DTOs;

public record CategoryDto(int Id, string Name, string? Description);
public record CategoryRequestDto(string? Name, string? Description);

public record EquipmentDto(
    int Id, string Name, string? Brand, string? Description,
    decimal PricePerDay, decimal Deposit, bool IsAvailable,
    int CategoryId, string CategoryName);

public record EquipmentRequestDto(
    string? Name, string? Brand, string? Description,
    decimal PricePerDay, decimal Deposit, int CategoryId,
    bool IsAvailable = true);

public record CustomerDto(int Id, string FullName, string? Organization, string Phone, string Email);
public record CustomerRequestDto(string? FullName, string? Organization, string? Phone, string? Email);

public record RentalDto(
    int Id, int EquipmentId, string EquipmentName,
    int CustomerId, string CustomerName,
    DateTime StartDate, DateTime EndDate,
    string Purpose, string Status,
    bool NeedsSetup, decimal SetupPrice, decimal TotalPrice);

public record RentalCreateDto(
    int EquipmentId, int CustomerId,
    DateTime StartDate, DateTime EndDate,
    string? Purpose, bool NeedsSetup, decimal SetupPrice);

public record RentalUpdateDto(
    DateTime StartDate, DateTime EndDate,
    string? Purpose, string? Status,
    bool NeedsSetup, decimal SetupPrice);