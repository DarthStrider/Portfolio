namespace RecipeApp.Api.Dtos;

public record RecipePhotoDto(int Id, string Url);

public static class PhotoUrls
{
    public const string Prefix = "/api/photos/";
}
public record PhotoUpload(IFormFile File, string Extension);
