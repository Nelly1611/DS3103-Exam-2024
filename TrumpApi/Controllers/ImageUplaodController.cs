using Microsoft.AspNetCore.Mvc;

namespace TrumpApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ImageUploadController : ControllerBase
{    
    
    private readonly IWebHostEnvironment _webHostEnviroment;

    public ImageUploadController(IWebHostEnvironment webHostEnvironment)
    {
        _webHostEnviroment = webHostEnvironment;
    }

    [HttpPost]
    public async Task<IActionResult> Post(IFormFile file)
    {

        string webRootPath = _webHostEnviroment.WebRootPath;
        string absolutePath = Path.Combine(webRootPath, "images", file.FileName);

        using(var fileStream = new FileStream(absolutePath, FileMode.Create))
        {
            await file.CopyToAsync(fileStream);
        }

        return Created();

    }

}