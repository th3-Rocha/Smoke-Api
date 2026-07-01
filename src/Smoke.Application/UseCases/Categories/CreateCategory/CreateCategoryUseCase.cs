using Smoke.Domain.Entities;
using Smoke.Domain.Repositories;

namespace Smoke.Application.UseCases.Categories.CreateCategory;



public class CreateCategoryUseCase(ICategoryRepository CategoryRepository)
{
    public async Task<CreateCategoryOutput> ExecuteAsync(CreateCategoryInput createCategoryInput)
    {
        var CategoryItem = new Category(createCategoryInput.Title);
        await CategoryRepository.AddAsync(CategoryItem);
        return new CreateCategoryOutput(CategoryItem.Id, CategoryItem.Title);
    }
}
