using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Controllers;
using RecipeApp.Api.Services;

namespace RecipeApp.Api.Controllers;

[ApiController]
[Route("api/photos")]
public class PhotosController(IPhotoStorage photoStorage): ControllerBase
{
    //file name is a new GUID every time, so the bytes behind the URL never change
    private const int OneYearInSecionds = 365 * 24 * 60 * 60;

    [HttpGet("{fileName}")]
    public IActionResult Get(string fileName)
    {
        Stream? stream = photoStorage.OpenRead(fileName);
        if (stream == null) return NotFound();

        Response.Headers.CacheControl = $"public, max-age={OneYearInSecionds}, immutable";
        Response.Headers.XContentTypeOptions = "nosniff";

        return File(stream, PhotoRules.ContentTypeFor(fileName));
    }
}
