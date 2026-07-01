using Smoke.Domain.Entities;

namespace Smoke.Domain.Repositories;



public interface ICategoryRepository
{
    Task<Category?> GetByIdAsync(Guid Id);
    Task<IEnumerable<Category>> GetAllAsync();
    Task AddAsync(Category category);
    Task DeleteAsync(Category category);
    Task DeleteByIdAsync(Guid id);
}
