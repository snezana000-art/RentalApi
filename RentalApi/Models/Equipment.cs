namespace RentalApi.Models;

/// <summary>Музыкальный инструмент или звуковое оборудование, доступное для аренды.</summary>
public class Equipment
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Brand { get; set; }
    public string? Description { get; set; }
    public decimal PricePerDay { get; set; }
    public decimal Deposit { get; set; }
    public bool IsAvailable { get; set; } = true;

    public int CategoryId { get; set; }
    public Category? Category { get; set; }

    public List<Rental> Rentals { get; set; } = new();
}
