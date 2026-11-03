using System.Text.Encodings;
using System.Net.Mail;
using System.Text;
using System.ComponentModel.DataAnnotations;
using System.Security.Cryptography;
using BCrypt.Net;

// Регистрация (в нескольких блоках)

public class Register_Account
{
    // Валидность имени (результат -> bool)
    
    public bool Register_Name(Use_Data user_Data)
    {
        if (string.IsNullOrEmpty(user_Data.Name))
        {
            return false;
        }    
        return true;
    }

    // Валидность номера (результат -> bool)
    public bool Register_PhoneNumber(Use_Data user_Data)
    {
        char[] allowedChars = {'0', '1', '2', '3', '4', '5', '6', '7', '8', '9', '+'};
        int expectedLength = 12;

        if (string.IsNullOrEmpty(user_Data.PhoneNumber))
        {
            return false;
        }

        foreach (char c in user_Data.PhoneNumber)
        {
            if (!allowedChars.Contains(c))
            {
                return false;
            }
        }

        if ((user_Data.PhoneNumber.StartsWith("+79") && user_Data.PhoneNumber.Length == expectedLength) 
            || (user_Data.PhoneNumber.StartsWith("89") && user_Data.PhoneNumber.Length == expectedLength - 1))
        {
            return true; 
        }
        else
        {
            return false;
        }
    }

    // Валидность почты (результат -> bool)

    public bool Register_Email(Use_Data user_Data)
    {
        if (string.IsNullOrEmpty(user_Data.Email))
        {
            return false;
        }

        try
        {
            var mail = new MailAddress(user_Data.Email);
            return true;
        }
        catch (FormatException)
        {
            return false;
        }
    }

    public string HashPassword(Use_Data user_Data)
    {
        string hash = BCrypt.Net.BCrypt.HashPassword(user_Data.Password);
        user_Data.Password = hash;
        return user_Data.Password;
    }

    // Подтверждение пароля (результат -> bool) 

    public bool Confirm_Password(Use_Data user_Data)
    {
        return user_Data.Password == user_Data.Confirm_Password;
    }

    // Присвоение _username_ (результат -> string)

    public string Register_Username(Use_Data user_Data)
    {
        char[] letters =
        {
            'a', 'b', 'c', 'd', 'e', 'f', 'g', 'h',
            'i', 'g', 'k', 'l', 'm', 'n', 'o', 'p',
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
            // int index_1 = RandomNumberGenerator.GetInt32(0, letters.Length);
            // int index_2 = RandomNumberGenerator.GetInt32(0, numbers.Length);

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

        user_Data.Username = "_" + gen + "_"; 
        return user_Data.Username;
    }

    // Присвоение ID пользователя (результат -> string)

    public string Register_UserId(Use_Data user_Data)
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
        
        user_Data.User_Id = id;
        return user_Data.User_Id;
    }

    // Время регистрации аккаунта (результат -> DateTimeOffset)

    public DateTimeOffset Register_Time(Use_Data user_Data)
    {
        user_Data.Create_Account = DateTimeOffset.Now;
        return user_Data.Create_Account;
    }

    public string Register_Photo(Use_Data user_Data)
    {
        return user_Data.User_Photo;
    }

    public string Register_Login(Use_Data user_Data)
    {
        if (Register_Email(user_Data))
        {
            return user_Data.Email;
        }
        else if (Register_PhoneNumber(user_Data))
        {
            return user_Data.PhoneNumber;
        }

        return "Невалидный логин";
    }
}