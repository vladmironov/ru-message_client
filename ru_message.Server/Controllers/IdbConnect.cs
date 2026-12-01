using Microsoft.AspNetCore.Mvc;
using ru_message.Shared.Models;
using Npgsql;
using Org.BouncyCastle.Crypto.Paddings;
using BCrypt.Net;

namespace ru_message.Server.Controllers;

public interface IdbConnect
{
    Task dbConnAsync(Scoped_Data scoped_Data);
    Task dbRegConnAsync(Use_Data use_Data);
    Task<string?> get_password(string login);
    Task<int> verify_code(Scoped_Data scoped_Data);
    Task<Use_Data?> GetUserByLogin(string login);
}

public class dbConnect : IdbConnect
{   
    private readonly string _conn;
    private readonly IData _data;
    
    public dbConnect(IConfiguration configuration, IData data)
    {
        _conn = configuration.GetConnectionString("Default") ?? "";
        _data = data;
    }

    public async Task dbConnAsync(Scoped_Data scoped_Data)
    {
        var hash = _data.HashPassword(scoped_Data);
        var time = _data.dateTime(scoped_Data);
        var code = BCrypt.Net.BCrypt.HashPassword(scoped_Data.Code);
        
        string cmd = @"INSERT INTO admin_service.scoped_data (userlogin, usercode, userverify, userpassword, timecode) 
                        VALUES (@userlogin, @usercode, @userverify, @userpassword, @timecode)
                        ON CONFLICT (userlogin) DO UPDATE SET
                            usercode = EXCLUDED.usercode,
                            userverify = EXCLUDED.userverify,
                            userpassword = EXCLUDED.userpassword,
                            timecode = EXCLUDED.timecode
                        ";
               
        using (NpgsqlConnection connect = new NpgsqlConnection(_conn))
        using (NpgsqlCommand comm = new NpgsqlCommand(cmd, connect))
        { 
            comm.Parameters.AddWithValue("@usercode", code);
            comm.Parameters.AddWithValue("@userlogin", scoped_Data.Login ?? "");
            comm.Parameters.AddWithValue("@userverify", scoped_Data.Verify);
            comm.Parameters.AddWithValue("@userpassword", hash);
            comm.Parameters.AddWithValue("@timecode", time);

            await connect.OpenAsync();
            await comm.ExecuteNonQueryAsync();
        }
    }

    public async Task dbRegConnAsync(Use_Data use_Data)
    {
        string cmd = @"INSERT INTO admin_service.use_data (
                        name, phonenumber, email, username, user_id, password, 
                        confirm_conditions, user_photo, create_account) 
                       VALUES (
                        @name, @phonenumber, @email, @username, @user_id, @password, 
                        @confirm_conditions, @user_photo, @create_account)
                    ";
                        
        using (NpgsqlConnection connect = new NpgsqlConnection(_conn))
        using (NpgsqlCommand comm = new NpgsqlCommand(cmd, connect))
        { 
            comm.Parameters.AddWithValue("@name", use_Data.Name ?? (object)DBNull.Value);
            comm.Parameters.AddWithValue("@phonenumber", use_Data.PhoneNumber ?? (object)DBNull.Value);
            comm.Parameters.AddWithValue("@email", use_Data.Email ?? (object)DBNull.Value);
            comm.Parameters.AddWithValue("@username", use_Data.Username ?? (object)DBNull.Value);
            comm.Parameters.AddWithValue("@user_id", use_Data.User_Id ?? (object)DBNull.Value);
            comm.Parameters.AddWithValue("@password", use_Data.Password ?? (object)DBNull.Value);
            comm.Parameters.AddWithValue("@confirm_conditions", use_Data.Confirm_Conditions);
            comm.Parameters.AddWithValue("@user_photo", use_Data.User_Photo ?? (object)DBNull.Value);
            comm.Parameters.AddWithValue("@create_account", use_Data.Create_Account);

            await connect.OpenAsync();
            await comm.ExecuteNonQueryAsync();
        }
    }

    public async Task<string?> get_password(string login)
    {
        string sql = "SELECT userpassword FROM admin_service.scoped_data WHERE userlogin = @login";
    
        await using var connection = new NpgsqlConnection(_conn);
        await using var command = new NpgsqlCommand(sql, connection);
        command.Parameters.AddWithValue("@login", login);

        await connection.OpenAsync();
        var pas = await command.ExecuteScalarAsync();
        
        return pas?.ToString();
    }

    public async Task<Use_Data?> GetUserByLogin(string login)
    {
        string sql = "SELECT user_id, username, password FROM admin_service.use_data WHERE email = @login OR phonenumber = @login";
        await using var connection = new NpgsqlConnection(_conn);
        await using var command = new NpgsqlCommand(sql, connection);

        command.Parameters.AddWithValue("@login", login);
        await connection.OpenAsync();

        var pas = await command.ExecuteReaderAsync();

        if (await pas.ReadAsync()) 
        {
            return new Use_Data
            {
                Email = pas["email"] == DBNull.Value ? null : pas["email"].ToString(),
                PhoneNumber = pas["phonenumber"] == DBNull.Value ? null : pas["phonenumber"].ToString(),
                Username = pas["username"].ToString() ?? "",
                Password = pas["password"].ToString() ?? ""
            };
        }
        return null;
    }

    public async Task<int> verify_code(Scoped_Data scoped_Data)
    {
        string sql = "SELECT usercode, timecode FROM admin_service.scoped_data WHERE userlogin = @userlogin";
        await using var connection = new NpgsqlConnection(_conn);
        await using var command = new NpgsqlCommand(sql, connection);

        command.Parameters.AddWithValue("@userlogin", scoped_Data.Login ?? "");

        await connection.OpenAsync();
        
        await using var reader = await command.ExecuteReaderAsync();
        
        if (await reader.ReadAsync())
        {
            string h_code = reader["usercode"].ToString() ?? "";
            bool valid = BCrypt.Net.BCrypt.Verify(scoped_Data.Code, h_code);

            if ((DateTime.UtcNow - (DateTime)reader["timecode"] < TimeSpan.FromSeconds(90)) && valid)
            {
                return 1;
            }
            else if (DateTime.UtcNow - (DateTime)reader["timecode"] >= TimeSpan.FromSeconds(90))
            {
                return -1;
            }
        }
        
        return 0;
    }
}