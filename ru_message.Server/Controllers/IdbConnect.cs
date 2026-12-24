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
    Task<(string? Password, bool Verify)> get_data(string login);
    Task<int> verify_code(Scoped_Data scoped_Data);
    Task<Use_Data?> GetUserByLogin(string login);
    Task<bool> LoginExists(string login);
    Task<bool> UpdateResendCode(Scoped_Data scoped_Data);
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
            comm.Parameters.AddWithValue("@userverify", false);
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

    public async Task<(string? Password, bool Verify)> get_data(string login)
    {
        string sql = "SELECT userpassword, userverify FROM admin_service.scoped_data WHERE userlogin = @login";
    
        await using var connection = new NpgsqlConnection(_conn);
        await using var command = new NpgsqlCommand(sql, connection);
        command.Parameters.AddWithValue("@login", login);

        await connection.OpenAsync();
        await using (var pas = await command.ExecuteReaderAsync())
        {
            if (await pas.ReadAsync())
            {
                var password = pas["userpassword"]?.ToString();
                var verify = pas["userverify"] != DBNull.Value && Convert.ToBoolean(pas["userverify"]);
                return (password, verify);
            }
        };

        return (null, false);
    }

    public async Task<Use_Data?> GetUserByLogin(string login)
    {
        string sql = "SELECT user_id, password FROM admin_service.use_data WHERE email = @login OR phonenumber = @login";
        await using var connection = new NpgsqlConnection(_conn);
        await using var command = new NpgsqlCommand(sql, connection);

        command.Parameters.AddWithValue("@login", login);
        await connection.OpenAsync();

        var pas = await command.ExecuteReaderAsync();

        if (await pas.ReadAsync()) 
        {
            return new Use_Data
            {
                User_Id = pas["user_id"] == DBNull.Value ? null : Convert.ToString(pas["user_id"]),
                Password = pas["password"].ToString() ?? ""
            };
        }
        return null;
    }

    public async Task<bool> LoginExists(string login)
    {
        string sql = @"SELECT 1 FROM admin_service.use_data 
                   WHERE lower(email) = lower(@login) OR phonenumber = @login 
                   LIMIT 1";

        await using var connection = new NpgsqlConnection(_conn);
        await using var command = new NpgsqlCommand(sql, connection);
        command.Parameters.AddWithValue("@login", login);

        await connection.OpenAsync();
        var result = await command.ExecuteScalarAsync();
        return result != null;
    }

    public async Task<bool> UpdateResendCode(Scoped_Data scoped_Data)
    {
        var code = BCrypt.Net.BCrypt.HashPassword(scoped_Data.Code);
        var time = _data.dateTime(scoped_Data);

        string cmd = @"UPDATE admin_service.scoped_data 
                    SET usercode = @usercode,
                        userverify = false,
                        timecode = @timecode
                    WHERE userlogin = @userlogin";

        await using var connect = new NpgsqlConnection(_conn);
        await using var comm = new NpgsqlCommand(cmd, connect);

        comm.Parameters.AddWithValue("@usercode", code);
        comm.Parameters.AddWithValue("@timecode", time);
        comm.Parameters.AddWithValue("@userlogin", scoped_Data.Login ?? "");

        await connect.OpenAsync();
        return await comm.ExecuteNonQueryAsync() > 0;
    }

    public async Task<int> verify_code(Scoped_Data scoped_Data)
    {
        string sql = "SELECT usercode, timecode FROM admin_service.scoped_data WHERE userlogin = @userlogin";
        await using var connection = new NpgsqlConnection(_conn);
        await using var command = new NpgsqlCommand(sql, connection);

        command.Parameters.AddWithValue("@userlogin", scoped_Data.Login ?? "");

        await connection.OpenAsync();
        bool vr = false;
        
        await using (var reader = await command.ExecuteReaderAsync()) 
        {
            if (await reader.ReadAsync())
            {
                string h_code = reader["usercode"].ToString() ?? "";
                bool valid = BCrypt.Net.BCrypt.Verify(scoped_Data.Code, h_code);

                if ((DateTime.UtcNow - (DateTime)reader["timecode"] < TimeSpan.FromSeconds(90)) && valid)
                {
                    vr = true;
                    scoped_Data.Verify = true;
                }
                else if (DateTime.UtcNow - (DateTime)reader["timecode"] >= TimeSpan.FromSeconds(90))
                {
                    return -1;
                }
            }
        }

        if (vr)
        {
            string upd = "UPDATE admin_service.scoped_data SET userverify = true WHERE userlogin = @userlogin";
            await using var updCmd = new NpgsqlCommand(upd, connection);
            updCmd.Parameters.AddWithValue("@userlogin", scoped_Data.Login ?? "");
            await updCmd.ExecuteNonQueryAsync();

            return 1;
        }

        return 0;
    }
}