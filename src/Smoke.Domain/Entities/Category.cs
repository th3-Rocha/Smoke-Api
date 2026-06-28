namespace Smoke.Domain.Entities;


public class Category
{
    public Guid Id { get; private set; }
    public string Title { get; private set; } = string.Empty;
    public Game Games { get; private set; } = null!;

    private Category()
    {


    }
    public Category(string title)
    {
        if (string.IsNullOrWhiteSpace(title))
        {
            throw new ArgumentException("title must not be empty");
        }
        Id = Guid.NewGuid();
        Title = title.Trim();
    }
    public void ChangeTitle(string title)
    {
        if (string.IsNullOrWhiteSpace(title))
        {
            throw new ArgumentException("the title is empty");
        }
        Title = title.Trim();
    }
}
