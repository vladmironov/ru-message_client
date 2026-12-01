using System.Security.Cryptography;
using BCrypt.Net;

namespace ru_message.Server.Controllers;
public interface ICode
{
    string GenerateCode();
}

public class GenCode : ICode
{
    public string GenerateCode()
    {
        string code = "";
        RandomNumberGenerator random = RandomNumberGenerator.Create();

        int length = 5;
        char[] numbers = ['0', '1', '2', '3', '4', '5', '6', '7', '8', '9'];
        char[] chars = new char[length];

        using (random)
        {
            for (int i = 0; i < length; i++)
            {
                int index = RandomNumberGenerator.GetInt32(0, numbers.Length);
                chars[i] = numbers[index];
                code += chars[i];
            }
        }
        return code;
    }
}