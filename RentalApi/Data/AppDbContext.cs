using Microsoft.EntityFrameworkCore;
using RentalApi.Models;

namespace RentalApi.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Equipment> Equipment => Set<Equipment>();
    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<Rental> Rentals => Set<Rental>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Category>(e =>
        {
            e.Property(c => c.Name).IsRequired().HasMaxLength(100);
            e.Property(c => c.Description).HasMaxLength(500);
        });

        modelBuilder.Entity<Equipment>(e =>
        {
            e.Property(x => x.Name).IsRequired().HasMaxLength(150);
            e.Property(x => x.Brand).HasMaxLength(100);
            e.Property(x => x.Description).HasMaxLength(500);
            e.Property(x => x.PricePerDay).HasPrecision(10, 2);
            e.Property(x => x.Deposit).HasPrecision(10, 2);

            e.HasOne(x => x.Category)
             .WithMany(c => c.Equipment)
             .HasForeignKey(x => x.CategoryId)
             .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Customer>(e =>
        {
            e.Property(c => c.FullName).IsRequired().HasMaxLength(150);
            e.Property(c => c.Organization).HasMaxLength(150);
            e.Property(c => c.Phone).IsRequired().HasMaxLength(30);
            e.Property(c => c.Email).IsRequired().HasMaxLength(150);
            e.HasIndex(c => c.Email).IsUnique();
        });

        modelBuilder.Entity<Rental>(e =>
        {
            e.Property(r => r.SetupPrice).HasPrecision(10, 2);
            e.Property(r => r.TotalPrice).HasPrecision(10, 2);
            e.Property(r => r.Purpose).HasConversion<string>().HasMaxLength(20);
            e.Property(r => r.Status).HasConversion<string>().HasMaxLength(20);

            e.HasOne(r => r.Equipment)
             .WithMany(x => x.Rentals)
             .HasForeignKey(r => r.EquipmentId)
             .OnDelete(DeleteBehavior.Restrict);

            e.HasOne(r => r.Customer)
             .WithMany(c => c.Rentals)
             .HasForeignKey(r => r.CustomerId)
             .OnDelete(DeleteBehavior.Restrict);
        });

        Seed(modelBuilder);
    }

    private static DateTime D(int day) => new(2026, 12, day, 0, 0, 0, DateTimeKind.Utc);

    private static void Seed(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Category>().HasData(
            new Category { Id = 1, Name = "Гитары и басы",          Description = "Электро-, акустические и бас-гитары" },
            new Category { Id = 2, Name = "Клавишные",              Description = "Синтезаторы и цифровые пианино" },
            new Category { Id = 3, Name = "Ударные",                Description = "Ударные установки и перкуссия" },
            new Category { Id = 4, Name = "Звуковое оборудование",  Description = "Акустические системы, микшерные пульты, усилители" },
            new Category { Id = 5, Name = "Микрофоны и студия",     Description = "Микрофоны, стойки, студийное оборудование" }
        );

        modelBuilder.Entity<Equipment>().HasData(
            new Equipment { Id = 1, Name = "Электрогитара Stratocaster",      Brand = "Fender",   PricePerDay = 1200m, Deposit = 30000m, IsAvailable = true,  CategoryId = 1, Description = "Американская серия, в комплекте чехол и кабель" },
            new Equipment { Id = 2, Name = "Цифровое пианино P-125",          Brand = "Yamaha",   PricePerDay = 1500m, Deposit = 40000m, IsAvailable = true,  CategoryId = 2, Description = "88 клавиш, стойка и педаль" },
            new Equipment { Id = 3, Name = "Ударная установка Export",        Brand = "Pearl",    PricePerDay = 2000m, Deposit = 50000m, IsAvailable = true,  CategoryId = 3, Description = "5 барабанов, тарелки и стойки" },
            new Equipment { Id = 4, Name = "Активная акустическая система (пара)", Brand = "JBL", PricePerDay = 2500m, Deposit = 45000m, IsAvailable = false, CategoryId = 4, Description = "EON615, 1000 Вт, со стойками" },
            new Equipment { Id = 5, Name = "Студийный микрофон SM7B",         Brand = "Shure",    PricePerDay = 800m,  Deposit = 25000m, IsAvailable = false, CategoryId = 5, Description = "Динамический, с микрофонной стойкой" }
        );

        modelBuilder.Entity<Customer>().HasData(
            new Customer { Id = 1, FullName = "Иванов Иван Иванович",     Organization = "Ивент-агентство «Праздник»", Phone = "+79001112233", Email = "ivanov@example.com" },
            new Customer { Id = 2, FullName = "Петрова Анна Сергеевна",   Organization = "Киностудия «Кадр»",          Phone = "+79002223344", Email = "petrova@example.com" },
            new Customer { Id = 3, FullName = "Сидоров Пётр Алексеевич",  Organization = "Ресторан «Лофт»",            Phone = "+79003334455", Email = "sidorov@example.com" },
            new Customer { Id = 4, FullName = "Кузнецова Мария Олеговна", Organization = null,                         Phone = "+79004445566", Email = "kuznetsova@example.com" },
            new Customer { Id = 5, FullName = "Смирнов Дмитрий Павлович", Organization = "Подкаст-студия «Эфир»",      Phone = "+79005556677", Email = "smirnov@example.com" }
        );

        modelBuilder.Entity<Rental>().HasData(
            new Rental { Id = 1, EquipmentId = 1, CustomerId = 1, StartDate = D(1),  EndDate = D(3),  Purpose = RentalPurpose.Event,     Status = RentalStatus.Completed, NeedsSetup = false, SetupPrice = 0m,    TotalPrice = 2400m },
            new Rental { Id = 2, EquipmentId = 2, CustomerId = 2, StartDate = D(5),  EndDate = D(6),  Purpose = RentalPurpose.Filming,   Status = RentalStatus.Completed, NeedsSetup = true,  SetupPrice = 1000m, TotalPrice = 2500m },
            new Rental { Id = 3, EquipmentId = 4, CustomerId = 3, StartDate = D(18), EndDate = D(21), Purpose = RentalPurpose.Event,     Status = RentalStatus.Active,    NeedsSetup = true,  SetupPrice = 2000m, TotalPrice = 9500m },
            new Rental { Id = 4, EquipmentId = 3, CustomerId = 4, StartDate = D(10), EndDate = D(12), Purpose = RentalPurpose.Rehearsal, Status = RentalStatus.Cancelled, NeedsSetup = false, SetupPrice = 0m,    TotalPrice = 4000m },
            new Rental { Id = 5, EquipmentId = 5, CustomerId = 5, StartDate = D(17), EndDate = D(20), Purpose = RentalPurpose.Filming,   Status = RentalStatus.Active,    NeedsSetup = true,  SetupPrice = 500m,  TotalPrice = 2900m }
        );
    }
}
