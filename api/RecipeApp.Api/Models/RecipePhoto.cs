namespace RecipeApp.Api.Models;

public class RecipePhoto
{
    public int Id { get; set; }
    public int RecipeId { get; set; }
    public Recipe Recipe { get; set; } = null!;
    public string FileName { get; set; } = string.Empty;
    public int Position { get; set; }
}
