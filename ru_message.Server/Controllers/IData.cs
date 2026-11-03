using ru_message.Shared.Models;
using System.Security.Cryptography;

public interface IData
{
    string Register_UserId(Scoped_Data scoped_Data);
    string HashPassword(Scoped_Data scoped_Data);
    string HashConfPassword(Scoped_Data scoped_Data);
    DateTime dateTime(Scoped_Data scoped_Data);
    int Valid_Password(Scoped_Data scoped_Data);
}

public class GetData : IData
{
    public string Register_UserId(Scoped_Data scoped_Data)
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
        
        scoped_Data.User_Id = id;
        return scoped_Data.User_Id;
    }

    public string HashPassword(Scoped_Data scoped_Data)
    {
        string hash = BCrypt.Net.BCrypt.HashPassword(scoped_Data.Password);
        scoped_Data.Password = hash;
        return scoped_Data.Password;
    }

    public string HashConfPassword(Scoped_Data scoped_Data)
    {
        string hash = BCrypt.Net.BCrypt.HashPassword(scoped_Data.ConfPassword);
        scoped_Data.ConfPassword = hash;
        return scoped_Data.ConfPassword;
    }

    public DateTime dateTime(Scoped_Data scoped_Data)
    {
        scoped_Data.Time = DateTime.UtcNow;
        return scoped_Data.Time;
    }

    public int Valid_Password(Scoped_Data scoped_Data)
    {
        if ((scoped_Data.Password == scoped_Data.ConfPassword) && 
            scoped_Data.Password.Length >= 8 && scoped_Data.Password.Length <= 16)
        {
            return 1;
        }
        else if (scoped_Data.Password != scoped_Data.ConfPassword)
        {
            return 0;
        }
        else if (scoped_Data.Password.Length < 8 || scoped_Data.Password.Length > 16)
        {
            return -1;
        }
        return 500;
    }
}