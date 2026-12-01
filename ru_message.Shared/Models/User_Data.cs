// Структура для получения данных пользователя { get; set; }
using System.ComponentModel.DataAnnotations;

public class User_Data
{
    public string Name { get; set; }
    public string PhoneNumber { get; set; }
    public string Email { get; set; }
    public string Username { get; set; }
    public string User_Id { get; set; }
    public string Password { get; set; }
    public string Confirm_Password { get; set; }
    public DateTimeOffset Create_Account { get; set; }
    public bool Confirm_Conditions { get; set; }
    public string User_Photo { get; set; }

    public override string ToString()
    {
        return $"Name: {Name}\nPhoneNumber/Email: {PhoneNumber ?? Email}\nUsername: {Username}\nPassword: {Password}\nConfirm_Password: {Confirm_Password}\nID: {User_Id}\nTime of create account: {Create_Account}\nConfirm_Conditions: {Confirm_Conditions}\nUser_Photo: {User_Photo}";
    }
}