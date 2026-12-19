namespace RentalApi.Models;

public class Rental
{
    public int Id { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public RentalPurpose Purpose { get; set; }
    public RentalStatus Status { get; set; }

    /// <summary>Нужна ли услуга подключения и настройки оборудования.</summary>
    public bool NeedsSetup { get; set; }
    public decimal SetupPrice { get; set; }

    /// <summary>Итого: аренда за все дни + услуга настройки.</summary>
    public decimal TotalPrice { get; set; }

    public int EquipmentId { get; set; }
    public Equipment? Equipment { get; set; }

    public int CustomerId { get; set; }
    public Customer? Customer { get; set; }
}
