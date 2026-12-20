using RentalApi.Models;

namespace RentalApi.Repositories;

public interface IRepository<T> where T : class
{
    Task<List<T>> GetAllAsync();
    Task<T?> GetByIdAsync(int id);
    Task AddAsync(T entity);
    void Remove(T entity);
}

public interface ICategoryRepository : IRepository<Category>
{
    Task<bool> HasEquipmentAsync(int categoryId);
}

public interface IEquipmentRepository : IRepository<Equipment>
{
    Task<bool> HasRentalsAsync(int equipmentId);
}

public interface ICustomerRepository : IRepository<Customer>
{
    Task<bool> EmailExistsAsync(string email, int? exceptCustomerId = null);
    Task<bool> HasRentalsAsync(int customerId);
}

public interface IRentalRepository : IRepository<Rental>
{
}

public interface IUnitOfWork
{
    ICategoryRepository Categories { get; }
    IEquipmentRepository Equipment { get; }
    ICustomerRepository Customers { get; }
    IRentalRepository Rentals { get; }

    Task<int> SaveChangesAsync();
}