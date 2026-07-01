using Smoke.Application.UseCases.Categories.CreateCategory;
using Smoke.Application.UseCases.Categories.DeleteCategory;
using Smoke.Application.UseCases.Categories.GetAllCategories;
using Smoke.Application.UseCases.Categories.GetCategory;
namespace Smoke.API.Endpoints;

public static class CategoryEndpoints
{
    public record UpdateCategoryRequest(string? Title);

    public static void MapCategoryEndpoints(this IEndpointRouteBuilder app)
    {
        var groupCategories = app.MapGroup("/api/categories").WithTags("Categories");
        groupCategories.MapPost("/", async (CreateCategoryInput input, CreateCategoryUseCase useCase) =>
        {
            var result = await useCase.ExecuteAsync(input);
            return Results.Created($"/api/games/{result.Id}", result);
        }).WithTags("Categories");

        groupCategories.MapGet("/", async (GetAllCategoryUseCase useCase) =>
        {
            var result = await useCase.ExecuteAsync();
            return Results.Ok(result);
        }).WithTags("Categories");

        groupCategories.MapGet("/{id:guid}", async (Guid id, GetCategoryUseCase useCase) =>
        {
            var input = new GetCategoryInput(id);
            try
            {
                var result = await useCase.ExecuteAsync(input);
                return Results.Ok(result);
            }
            catch (Exception ex)
            {

                return Results.NotFound(new { Message = ex.Message });
            }
        }).WithTags("Categories");
        groupCategories.MapDelete("/{id:guid}", async (Guid id, DeleteCategoryUseCase useCase) =>
        {
            var input = new DeleteCategoryInput(id);
            try
            {
                var result = await useCase.ExecuteAsync(input);
                return Results.NoContent();
            }
            catch (Exception ex)
            {

                return Results.NotFound(new { Message = ex.Message });
            }
        }).WithTags("Categories");


    }

}
