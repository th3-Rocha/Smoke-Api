using Smoke.Domain.Repositories;
using Smoke.Domain.Entities;
using Smoke.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;


namespace Smoke.Infrastructure.Repositories;

public class CategoryRepository(AppDbContext context) : ICategoryRepository
{


    public async Task<Category?> GetByIdAsync(Guid id)
    {
        return await context.Categories.FindAsync(id);
    }
    public async Task<IEnumerable<Category>> GetAllAsync()
    {
        IQueryable<Category> query = context.Categories;

        return await query.ToListAsync();
    }
    public async Task AddAsync(Category category)
    {
        context.Categories.Add(category);
        await context.SaveChangesAsync();
    }
    public async Task UpdateAsync(Category category)
    {
        context.Categories.Update(category);
        await context.SaveChangesAsync();
    }
    public async Task DeleteAsync(Category category)
    {
        context.Categories.Remove(category);
        await context.SaveChangesAsync();
    }
    public async Task DeleteByIdAsync(Guid id)
    {
        await context.Categories
                .Where(c => c.Id == id)
                .ExecuteDeleteAsync();
    }
}
