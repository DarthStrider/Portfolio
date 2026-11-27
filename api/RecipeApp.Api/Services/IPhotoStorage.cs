namespace RecipeApp.Api.Services;

public interface IPhotoStorage
{
    ///<summary> Saves the photo under a new random name and returns that name</summary>
    Task<string> SaveAsync(Stream content, string extension);
    /// <summary>Opens a saved photo, or returns null if it doesn't exist.</summary>
    Stream? OpenRead(string filename);
    /// <summary>Deletes a saved photo. Does nothing if it doesn't exist.</summary>
    void Delete(string filename);
}
