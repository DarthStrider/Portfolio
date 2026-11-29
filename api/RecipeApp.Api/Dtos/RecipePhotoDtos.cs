namespace RecipeApp.Api.Dtos;

public record RecipePhotoDto(int id, string Url);

public static class PhotoUrls
{
    public const string Prefix = "api/photos/";
}
