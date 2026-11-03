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
        string url = "";
        string? photo_id = "";
        string type = "";

        if (file == null)
        {
            url = "";
        }
        
        if (file != null)
        {
            char[] symbols = [
                'a', 'b', 'c', 'd', 'e', 'f', 'g', 'h', 'i',
                'j', 'k', 'l', 'm', 'n', 'o', 'p', 'q', 'r',
                's', 't', 'u', 'v', 'w', 'x', 'y', 'z',
                'A', 'B', 'C', 'D', 'E', 'F', 'G', 'H', 'I',
                'J', 'K', 'L', 'M', 'N', 'O', 'P', 'Q', 'R',
                'S', 'T', 'U', 'V', 'W', 'X', 'Y', 'Z',
                '0', '1', '2', '3', '4', '5', '6', '7', '8', '9'
            ];
            RandomNumberGenerator random = RandomNumberGenerator.Create();

            int bytes = 32;
            char[] id_chars = new char[bytes];

            using (random)
            {
                for (int i = 0; i < bytes; ++i)
                {
                    int rand_index = RandomNumberGenerator.GetInt32(0, symbols.Length);
                    id_chars[i] = symbols[rand_index];
                    photo_id += id_chars[i];
                }
            }

            if (file?.ContentType == "image/png") type = ".png";
            else if (file?.ContentType == "image/jpeg") type = ".jpg";
            else if (file?.ContentType == "image/webp") type = ".webp";
            else if (file?.ContentType == "image/svg") type = ".svg";
            else if (file?.ContentType == "image/tif" || file?.ContentType == "/image/tiff") type = ".tif";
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
    }
}