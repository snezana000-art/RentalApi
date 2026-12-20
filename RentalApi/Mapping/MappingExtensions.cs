using RentalApi.DTOs;
using RentalApi.Models;

namespace RentalApi.Mapping;

public static class MappingExtensions
{
    // Category
    public static CategoryDto ToDto(this Category c)
        => new(c.Id, c.Name, c.Description);

    public static Category ToEntity(this CategoryRequestDto d)
        => new() { Name = d.Name!.Trim(), Description = d.Description?.Trim() };

    public static void UpdateEntity(this CategoryRequestDto d, Category c)
    {
        c.Name = d.Name!.Trim();
        c.Description = d.Description?.Trim();
    }

    // Equipment
    public static EquipmentDto ToDto(this Equipment e)
        => new(e.Id, e.Name, e.Brand, e.Description, e.PricePerDay, e.Deposit,
               e.IsAvailable, e.CategoryId, e.Category?.Name ?? string.Empty);

    public static Equipment ToEntity(this EquipmentRequestDto d)
    {
        var e = new Equipment();
        d.UpdateEntity(e);
        return e;
    }

    public static void UpdateEntity(this EquipmentRequestDto d, Equipment e)
    {
        e.Name = d.Name!.Trim();
        e.Brand = d.Brand?.Trim();
        e.Description = d.Description?.Trim();
        e.PricePerDay = d.PricePerDay;
        e.Deposit = d.Deposit;
        e.IsAvailable = d.IsAvailable;
        e.CategoryId = d.CategoryId;
    }

    // Customer
    public static CustomerDto ToDto(this Customer c)
        => new(c.Id, c.FullName, c.Organization, c.Phone, c.Email);

    public static Customer ToEntity(this CustomerRequestDto d)
    {
        var c = new Customer();
        d.UpdateEntity(c);
        return c;
    }

    public static void UpdateEntity(this CustomerRequestDto d, Customer c)
    {
        c.FullName = d.FullName!.Trim();
        c.Organization = d.Organization?.Trim();
        c.Phone = d.Phone!.Trim();
        c.Email = d.Email!.Trim();
    }

    // Rental
    public static RentalDto ToDto(this Rental r)
        => new(r.Id, r.EquipmentId, r.Equipment?.Name ?? string.Empty,
               r.CustomerId, r.Customer?.FullName ?? string.Empty,
               r.StartDate, r.EndDate, r.Purpose.ToString(), r.Status.ToString(),
               r.NeedsSetup, r.SetupPrice, r.TotalPrice);
}