namespace Smoke.Domain.Entities;


public class Category
{
    public Guid Id { get; private set; }
    public string Title { get; private set; } = string.Empty;
    public Game Games { get; private set; } = null!;
}
