using Microsoft.AspNetCore.Mvc;
using ru_message.Shared.Models;

namespace ru_message.Server.Controllers;

[ApiController]
[Route("api/RetPhoto")]
public class RetPhotoController : ControllerBase
{
    private readonly IGetPhoto _getPhoto;

    public RetPhotoController(IGetPhoto getPhoto)
    {
        _getPhoto = getPhoto;
    }

    [HttpGet]
    [Route("preview")]
    [Consumes("multipart/form-data")]
    public async Task<IActionResult> get_url([FromForm] Scoped_Data scoped_Data, [FromForm] IFormFile? file)
    {
        var url = await _getPhoto.get_photo(file, scoped_Data);
        Console.WriteLine(url);
        return Ok(url);    
    }
} 