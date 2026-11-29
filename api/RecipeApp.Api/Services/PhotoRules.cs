namespace RecipeApp.Api.Services;

public static class PhotoRules
{
    public const long MaxPhotoBytes = 10 * 1024 * 1024;
    public const int MaxPhotosPerRecipe = 10;

    public const int HeaderLength = 12;

    private static readonly byte[] Jpeg = [0xFF, 0xD8, 0xFF];
    private static readonly byte[] Png = [0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A];
    private static readonly byte[] Riff = "RIFF"u8.ToArray();
    private static readonly byte[] Webp = "WEBP"u8.ToArray();

    public static string? DetectExtension(ReadOnlySpan<byte> header)
    {
        if (header.StartsWith(Jpeg)) return ".jpg";
        if (header.StartsWith(Png)) return ".png";
        if (header.Length >= HeaderLength && header.StartsWith(Riff) && header.Slice(8, 4).SequenceEqual(Webp)) return ".webp";

        return null;
    }

    public static string ContentTypeFor(string fileName) => Path.GetExtension(fileName) switch
    {
        ".jpg" => "image/jpeg",
        ".png" => "image/png",
        ".webp" => "image/webp",
        _ => "application/octet-stream"
    };
}
