
using Smoke.Domain.Repositories;

namespace Smoke.Application.UseCases.Categories.DeleteCategory;



public class DeleteCategoryUseCase(ICategoryRepository CategoryRepository)
{
    public async Task<DeleteCategoryOutput> ExecuteAsync(DeleteCategoryInput deleteCategoryInput)
    {
        await CategoryRepository.DeleteByIdAsync(deleteCategoryInput.Id);
        return new DeleteCategoryOutput(deleteCategoryInput.Id);
    }
}
