using ru_message.Shared.Models;
using System.Security.Cryptography;

public interface IData
{
    string HashPassword(Scoped_Data scoped_Data);
    DateTime dateTime(Scoped_Data scoped_Data);
    int Valid_Password(Scoped_Data scoped_Data, string ret_passwd);
}

public class GetData : IData
{
    public string HashPassword(Scoped_Data scoped_Data)
    {
        string hash = BCrypt.Net.BCrypt.HashPassword(scoped_Data.Password);
        scoped_Data.Password = hash;
        return scoped_Data.Password;
    }

    public DateTime dateTime(Scoped_Data scoped_Data)
    {
        scoped_Data.Time = DateTime.UtcNow;
        return scoped_Data.Time;
    }

    public int Valid_Password(Scoped_Data scoped_Data, string ret_passwd)
    {
        if ((scoped_Data.Password == ret_passwd) && 
            scoped_Data.Password.Length >= 8 && scoped_Data.Password.Length <= 16)
        {
            return 1;
        }
        else if (scoped_Data.Password != ret_passwd)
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