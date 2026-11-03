// Таблица с пользователями
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using BCrypt.Net;
using System.IO;
using System.Text.Json;

public class Table_of_Users
{
    public static List<Use_Data> users = new List<Use_Data>();
    public string log_file = "log_users.json";

    public Table_of_Users()
    {
        if (!File.Exists(log_file)) 
        {
            File.WriteAllText(log_file, "[]");
        }
    }

    public void AddUser(Use_Data use_Data)
    {
        string text = File.ReadAllText(log_file);
        if (!string.IsNullOrEmpty(text))
        {
            users = JsonConvert.DeserializeObject<List<Use_Data>>(text);
        }

        if (use_Data != null)
        {
            users.Add(use_Data);
            SaveList();
        }
        
    }

    public void SaveList()
    {
        string json = JsonConvert.SerializeObject(users, Formatting.Indented);
        File.WriteAllText(log_file, json);
    }

}