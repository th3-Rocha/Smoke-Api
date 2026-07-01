
using Smoke.Domain.Repositories;

namespace Smoke.Application.UseCases.Categories.GetAllCategories;



public class GetAllCategoryUseCase(ICategoryRepository CategoryRepository)
{
    public async Task<GetAllCategoryOutput> ExecuteAsync()
    {
        var itemsCategories = await CategoryRepository.GetAllAsync();
        return new GetAllCategoryOutput(itemsCategories);
    }
}
