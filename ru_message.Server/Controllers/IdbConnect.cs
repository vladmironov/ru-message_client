using Microsoft.AspNetCore.Mvc;
using ru_message.Shared.Models;
using Npgsql;
using Org.BouncyCastle.Crypto.Paddings;

namespace ru_message.Server.Controllers;

public interface IdbConnect
{
    Task dbConnAsync(Scoped_Data scoped_Data);
    Task<int> verify_code(string code);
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
        var user_id = _data.Register_UserId(scoped_Data);
        var hash = _data.HashPassword(scoped_Data);
        var c_hash = _data.HashConfPassword(scoped_Data);
        var time = _data.dateTime(scoped_Data);
        
        string cmd = @"INSERT INTO admin_service.scoped_data (userlogin, usercode, userverify, user_id, userpassword, confpassword, confconditions, timecode, photo_url) 
                        VALUES (@userlogin, @usercode, @userverify, @user_id, @userpassword, @confpassword, @confconditions, @timecode, @photo_url)
                        ON CONFLICT (userlogin) DO UPDATE SET
                            usercode = EXCLUDED.usercode,
                            userverify = EXCLUDED.userverify,
                            userpassword = EXCLUDED.userpassword,
                            confpassword = EXCLUDED.confpassword,
                            confconditions = EXCLUDED.confconditions,
                            timecode = EXCLUDED.timecode,
                            photo_url = EXCLUDED.photo_url
                        ";
               
        using (NpgsqlConnection connect = new NpgsqlConnection(_conn))
        using (NpgsqlCommand comm = new NpgsqlCommand(cmd, connect))
        { 
            comm.Parameters.AddWithValue("@usercode", scoped_Data.Code);
            comm.Parameters.AddWithValue("@userlogin", scoped_Data.Login ?? "");
            comm.Parameters.AddWithValue("@userverify", scoped_Data.Verify);
            comm.Parameters.AddWithValue("@user_id", user_id);
            comm.Parameters.AddWithValue("@userpassword", hash);
            comm.Parameters.AddWithValue("@confpassword", c_hash);
            comm.Parameters.AddWithValue("@confconditions", scoped_Data.ConfConditions);
            comm.Parameters.AddWithValue("@timecode", time);
            comm.Parameters.AddWithValue("@photo_url", (object?)scoped_Data.PhotoURL ?? DBNull.Value);

            await connect.OpenAsync();
            await comm.ExecuteNonQueryAsync();
        }
    }

    public async Task<int> verify_code(string code)
    {
        string sql = "SELECT usercode, timecode FROM admin_service.scoped_data WHERE usercode = @code";
        await using var connection = new NpgsqlConnection(_conn);
        await using var command = new NpgsqlCommand(sql, connection);

        command.Parameters.AddWithValue("@code", code);

        await connection.OpenAsync();
        
        await using var reader = await command.ExecuteReaderAsync();
        
        while (await reader.ReadAsync())
        {
            if (DateTime.UtcNow - (DateTime)reader["timecode"] < TimeSpan.FromSeconds(90))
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