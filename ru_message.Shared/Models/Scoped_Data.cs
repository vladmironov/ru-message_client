using System.ComponentModel.DataAnnotations;

namespace ru_message.Shared.Models;

public class Scoped_Data
{
    public string? Name { get; set; }
    public string? Login { get; set; }
    public string? Password { get; set; }
    public string? ConfPassword { get; set; }
    public string? Code { get; set; }
    public bool ConfConditions { get; set; }
    public bool Verify { get; set; }
    public string? User_Id { get; set; }
    public DateTime Time { get; set; }
    public string? PhotoURL { get; set; }
}