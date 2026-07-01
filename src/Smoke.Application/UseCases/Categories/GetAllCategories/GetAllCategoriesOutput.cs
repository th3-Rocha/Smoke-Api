using Smoke.Domain.Entities;

namespace Smoke.Application.UseCases.Categories.GetAllCategories;

public record GetAllCategoryOutput(IEnumerable<Category> Categories);
