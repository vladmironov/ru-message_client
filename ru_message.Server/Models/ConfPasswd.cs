// Проверка на пароль
using ru_message.Shared.Models;

public class ConfPasswd
{
    public Scoped_Data scoped_Data { get; set; } = new();
    public string? rpasswd { get; set; }
}