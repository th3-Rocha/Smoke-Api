namespace Smoke.Domain.Entities;


public class Game
{
    public Guid Id { get; private set; }
    public string Title { get; private set; } = string.Empty;
    public int Price { get; private set; } = 0;
    public int Rating { get; private set; } = 0;
    public int Downloads { get; private set; } = 0;
    public string CoverUrl { get; private set; } = string.Empty;
    public Guid? CategoryID { get; private set; }
    public Category Category { get; private set; } = null!;

    private Game() { } // EF reader

    public Game(string title, Guid? categoryId = null, string? coverUrl = "", int? price = 0, int? rating = 0, int? downloads = 0)
    {
        if (string.IsNullOrWhiteSpace(title))
        {
            throw new ArgumentException("title must not be empty");
        }
        Id = Guid.NewGuid();
        Title = title.Trim();
        Price = price ?? 0;
        Rating = rating ?? 0;
        Downloads = downloads ?? 0;
        CategoryID = categoryId ?? null;
        CoverUrl = coverUrl ?? "";
    }
    public void ChangeCategoryID(Guid categoryId)
    {
        CategoryID = categoryId;
        return;

    }
    public void ChangeDownloads(int downloads)
    {
        Downloads = downloads;
        return;

    }
    public void ChangeRating(int rating)
    {
        Rating = rating;
        return;

    }
    public void ChangePrice(int price)
    {
        Price = price;
        return;

    }
    public void ChangeTitle(string title)
    {
        if (string.IsNullOrWhiteSpace(title))
        {
            throw new ArgumentException("the title is empty");
        }
        Title = title.Trim();
        return;
    }
    public void ChangeUrl(string url)
    {
        if (string.IsNullOrWhiteSpace(url))
        {
            throw new ArgumentException("the url is empty");
        }
        CoverUrl = url.Trim();
        return;

    }
}
