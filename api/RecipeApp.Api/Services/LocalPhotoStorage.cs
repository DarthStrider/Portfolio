namespace RecipeApp.Api.Services;

public class LocalPhotoStorage : IPhotoStorage
{

    private readonly string _root;

    public LocalPhotoStorage(IConfiguration configuration, IWebHostEnvironment environment)
    {
        string configurePath = configuration["Photos:Path"] ?? "photos";
        _root = Path.GetFullPath(configurePath, environment.ContentRootPath);
        Directory.CreateDirectory(_root);
    }

    public void Delete(string filename)
    {
        string? path = GetPath(filename);
        if(path is not null && File.Exists(path))
        {
            File.Delete(path);
        }

    }

    public Stream? OpenRead(string filename)
    {
        string? path = GetPath(filename);
        if(path is null || !File.Exists(path))
        {
            return null;
        }

        return File.OpenRead(path);
    }

    public async Task<string> SaveAsync(Stream content, string extension)
    {
        string fileName = $"{Guid.NewGuid():N}{extension}";
        string path = Path.Combine(_root, fileName);
        await using FileStream file = new FileStream(path, FileMode.CreateNew, FileAccess.Write);
        await content.CopyToAsync(file);
        return fileName;
    }

    private string? GetPath(string fileName)
    {
        bool isOurName = Path.GetFileName(fileName) == fileName && Guid.TryParseExact(Path.GetFileNameWithoutExtension(fileName), "N", out _);

        return isOurName ? Path.Combine(_root, fileName) : null;
    }
}
