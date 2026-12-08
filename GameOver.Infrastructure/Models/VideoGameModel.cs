namespace GameOver.Infrastructure.Models;

public class VideoGameModel : ProductModel
{
    public string Genre { get; set; } = string.Empty;
    public string Platform { get; set; } = string.Empty;
    public int AgeRating { get; set; }
    public bool IsDigital { get; set; }

    public override string GetCategory() => "Відеогра";
}
