using System.Security.Cryptography;

public interface IRegData
{
    string reg_username();
    string regUserid();
    Task<string?> urlphoto(RegRequest request);
}

public class RegData : IRegData
{
    private readonly IWebHostEnvironment _env;

    public RegData(IWebHostEnvironment env)
    {
        _env = env;
    }

    public string reg_username()
    {
        string username;
        
        char[] letters =
        {
            'a', 'b', 'c', 'd', 'e', 'f', 'g', 'h',
            'i', 'j', 'k', 'l', 'm', 'n', 'o', 'p',
            'q', 'r', 's', 't', 'u', 'v', 'w', 'x', 
            'y', 'z'
        };
        char[] numbers =
        {
            '0', '1', '2', '3', '4', '5', '6', '7', '8', '9'
        };
        
        RandomNumberGenerator generator = RandomNumberGenerator.Create();
        int Length = 8;
        string gen = "";
        char[] chars = new char[Length];

        using (generator)
        {
            for (int i = 0; i < Length; i++)
            {
                if (i < Length / 2)
                {
                    int index_1 = RandomNumberGenerator.GetInt32(0, letters.Length);
                    chars[i] = letters[index_1];
                    gen += chars[i];
                }
                else
                {
                    int index_2 = RandomNumberGenerator.GetInt32(0, numbers.Length);
                    chars[i] = numbers[index_2];
                    gen += chars[i];
                }
            }
        }

        username = "_" + gen + "_"; 
        return username;
    }

    public string regUserid()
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

        
        int bytes = 23;
        char[] id_chars = new char[bytes];
        string id = "";

        using (random)
        {
            for (int i = 0; i < bytes; ++i)
            {
                int rand_index = RandomNumberGenerator.GetInt32(0, symbols.Length);
                id_chars[i] = symbols[rand_index];

                if (i != 5 && i != 11 && i != 17)
                {
                    id += id_chars[i];
                }
                else
                {
                    id += '-';
                }
            }
        }
        
        return id;
    }

    public async Task<string?> urlphoto(RegRequest request)
    {
        string? photoUrl = null;
            
        var uploadFolder = Path.Combine(_env.WebRootPath, "uploads", "avatars");
            
        if (!Directory.Exists(uploadFolder))
        {
            Directory.CreateDirectory(uploadFolder);
        }

        if (request.Photo?.ContentType == "image/png" || request.Photo?.ContentType == "image/jpeg" ||
            request.Photo?.ContentType == "image/webp") {

            var fileName = Guid.NewGuid().ToString() + Path.GetExtension(request.Photo.FileName);
            var filePath = Path.Combine(uploadFolder, fileName);

            await using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await request.Photo.CopyToAsync(stream);
            }

            photoUrl = $"/uploads/avatars/{fileName}"; 
        }

        return photoUrl;
    }
}