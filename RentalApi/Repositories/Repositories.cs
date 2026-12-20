using Microsoft.EntityFrameworkCore;
using RentalApi.Data;
using RentalApi.Models;

namespace RentalApi.Repositories;

public class Repository<T> : IRepository<T> where T : class
{
    protected readonly AppDbContext Db;

    public Repository(AppDbContext db) => Db = db;

    public virtual async Task<List<T>> GetAllAsync()
        => await Db.Set<T>().AsNoTracking().ToListAsync();

    public virtual async Task<T?> GetByIdAsync(int id)
        => await Db.Set<T>().FindAsync(id);

    public async Task AddAsync(T entity)
        => await Db.Set<T>().AddAsync(entity);

    public void Remove(T entity)
        => Db.Set<T>().Remove(entity);
}

public class CategoryRepository : Repository<Category>, ICategoryRepository
{
    public CategoryRepository(AppDbContext db) : base(db) { }

    public override async Task<List<Category>> GetAllAsync()
        => await Db.Categories.AsNoTracking().OrderBy(c => c.Id).ToListAsync();

    public async Task<bool> HasEquipmentAsync(int categoryId)
        => await Db.Equipment.AnyAsync(e => e.CategoryId == categoryId);
}

public class EquipmentRepository : Repository<Equipment>, IEquipmentRepository
{
    public EquipmentRepository(AppDbContext db) : base(db) { }

    public override async Task<List<Equipment>> GetAllAsync()
        => await Db.Equipment.AsNoTracking()
            .Include(e => e.Category)
            .OrderBy(e => e.Id)
            .ToListAsync();

    public override async Task<Equipment?> GetByIdAsync(int id)
        => await Db.Equipment
            .Include(e => e.Category)
            .FirstOrDefaultAsync(e => e.Id == id);

    public async Task<bool> HasRentalsAsync(int equipmentId)
        => await Db.Rentals.AnyAsync(r => r.EquipmentId == equipmentId);
}

public class CustomerRepository : Repository<Customer>, ICustomerRepository
{
    public CustomerRepository(AppDbContext db) : base(db) { }

    public override async Task<List<Customer>> GetAllAsync()
        => await Db.Customers.AsNoTracking().OrderBy(c => c.Id).ToListAsync();

    public async Task<bool> EmailExistsAsync(string email, int? exceptCustomerId = null)
        => await Db.Customers.AnyAsync(c => c.Email == email && c.Id != exceptCustomerId);

    public async Task<bool> HasRentalsAsync(int customerId)
        => await Db.Rentals.AnyAsync(r => r.CustomerId == customerId);
}

public class RentalRepository : Repository<Rental>, IRentalRepository
{
    public RentalRepository(AppDbContext db) : base(db) { }

    public override async Task<List<Rental>> GetAllAsync()
        => await Db.Rentals.AsNoTracking()
            .Include(r => r.Equipment)
            .Include(r => r.Customer)
            .OrderBy(r => r.Id)
            .ToListAsync();

    public override async Task<Rental?> GetByIdAsync(int id)
        => await Db.Rentals
            .Include(r => r.Equipment)
            .Include(r => r.Customer)
            .FirstOrDefaultAsync(r => r.Id == id);
}

public class UnitOfWork : IUnitOfWork
{
    private readonly AppDbContext _db;

    public UnitOfWork(
        AppDbContext db,
        ICategoryRepository categories,
        IEquipmentRepository equipment,
        ICustomerRepository customers,
        IRentalRepository rentals)
    {
        _db = db;
        Categories = categories;
        Equipment = equipment;
        Customers = customers;
        Rentals = rentals;
    }

    public ICategoryRepository Categories { get; }
    public IEquipmentRepository Equipment { get; }
    public ICustomerRepository Customers { get; }
    public IRentalRepository Rentals { get; }

    public Task<int> SaveChangesAsync() => _db.SaveChangesAsync();
}