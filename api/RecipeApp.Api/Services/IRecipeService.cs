using RecipeApp.Api.Dtos;

namespace RecipeApp.Api.Services;

public interface IRecipeService
{
    Task<List<RecipeSummaryDto>> GetAllAsync(RecipeFilter? filter = null);
    Task<RecipeDto?> GetByIdAsync(int id); //null = not found
    Task<RecipeDto> CreateAsync(CreateRecipeRequest request);
    Task<bool> UpdateAsync(int id, UpdateRecipeRequest request); //false = not found
    Task<bool> DeleteAsync(int id);  //false = not found
    Task<bool> SetFavouriteAsync(int id, bool isFavourite); //false = not found
    Task<int?> CountPhotosAsync(int recipeId);
    Task<List<RecipePhotoDto>> AddPhotosAsync(int recipeId, List<PhotoUpload> uploads);
    Task<bool> DeletePhotoAsync(int recipeId, int photoId);
}
