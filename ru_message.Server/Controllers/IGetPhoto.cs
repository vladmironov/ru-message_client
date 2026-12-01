using ru_message.Shared.Models;
using System.Security.Cryptography;

namespace ru_message.Server.Controllers;

public interface IGetPhoto
{
    Task<string> get_photo(IFormFile file, Scoped_Data scoped_Data);
}

public class GetPhoto : IGetPhoto
{
    private readonly IdbConnect _idbConnect;
    private readonly IWebHostEnvironment _env;

    public GetPhoto(IdbConnect idbConnect, IWebHostEnvironment env)
    {
        _idbConnect = idbConnect;
        _env = env;
    }
    
    public async Task<string> get_photo(IFormFile file, Scoped_Data scoped_Data)
    {
        /*
        string url = "";
        string? photo_id = "";
        string type = "";

        if (file == null)
        {
            url = "";
        }
        
        if (file != null)
        {
            photo_id = Guid.NewGuid().ToString();

            if (file?.ContentType == "image/png") type = ".png";
            else if (file?.ContentType == "image/jpeg") type = ".jpg";
            else if (file?.ContentType == "image/webp") type = ".webp";
            url = "/avatars/" + photo_id + type;
        }

        var folder = Path.Combine(_env.WebRootPath, "avatars");
        Console.WriteLine("WebRootPath = " + (_env.WebRootPath ?? "<NULL>"));
        Directory.CreateDirectory(folder);
        var fullPath = Path.Combine(folder, photo_id + type);

        await using (var fs = System.IO.File.Create(fullPath))
            await file.CopyToAsync(fs);

        scoped_Data.PhotoURL = url;
        await _idbConnect.dbConnAsync(scoped_Data);
        return scoped_Data.PhotoURL;
        */

        return null;
    }
}