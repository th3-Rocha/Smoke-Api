
using Smoke.Domain.Repositories;

namespace Smoke.Application.UseCases.Categories.GetCategory;



public class GetCategoryUseCase(ICategoryRepository CategoryRepository)
{
    public async Task<GetCategoryOutput> ExecuteAsync(GetCategoryInput getCategoryInput)
    {
        var itemCategory = await CategoryRepository.GetByIdAsync(getCategoryInput.Id) ?? throw new Exception("not found");
        return new GetCategoryOutput(itemCategory.Id, itemCategory.Title);
    }
}
