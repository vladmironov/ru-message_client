using Microsoft.AspNetCore.Mvc;
using System.Security.Cryptography;
using MailKit;
using System.Net.Mail;
using MimeKit;
using MailKit.Net.Smtp;
using MailKit.Security;
using Npgsql;
using ru_message.Shared.Models;

namespace ru_message.Server.Controllers;

public interface IGetCode
{
    Task<int> get_code(Scoped_Data scoped_Data);
}

public class GetCode : IGetCode
{
    private readonly IConfiguration _configuration;
    private readonly ICode _code;
    // private readonly ILogger<GetCode> _logger;
    private readonly IdbConnect _connect;

    public GetCode(IConfiguration configuration, ICode code, ILogger<GetCode> logger, IdbConnect connect)
    {
        _configuration = configuration;
        _code = code;
        // _logger = logger;
        _connect = connect;
    }
    
    public async Task<int> get_code(Scoped_Data scoped_Data)
    {
        scoped_Data.Code = _code.GenerateCode();
        
        var serv = _configuration["EmailSettings:SmtpServer"];
        var smtp = int.Parse(_configuration["EmailSettings:SmtpPort"] ?? "");
        var email = _configuration["EmailSettings:SenderEmail"];
        var password = _configuration["EmailSettings:SenderPassword"];
        
        var message = new MimeMessage();
        message.From.Add(new MailboxAddress("Команда ru-message", email));

        int Register_Email()
        {
            if (string.IsNullOrEmpty(scoped_Data.Login))
            {
                return 0;
            }

            try
            {
                var mail = new MailAddress(scoped_Data.Login);
                return 1;
            }
            catch (FormatException)
            {
                return -1;
            }
        }

        if (Register_Email() == 1) {
            if (await _connect.LoginExists(scoped_Data.Login))
            {
                return -2;
            }
            message.To.Add(new MailboxAddress("", scoped_Data.Login));
            message.Subject = "Подтвердите вход в ru-message";

            message.Body = new TextPart("html") {
                Text = @$" <h3 align='center'> Вас приветствует команда ru-message! </h3> 
                        <p align='center'> Для подтверждения входа необходимо ввести следующий код: </p> 
                        <h4 align='center'> {scoped_Data.Code} </h4> "
            };
                    
            try
            {
                using (var client = new MailKit.Net.Smtp.SmtpClient())
                {
                    await client.ConnectAsync(serv, smtp, SecureSocketOptions.StartTls);
                    await client.AuthenticateAsync(email, password);
                    await client.SendAsync(message);
                    await client.DisconnectAsync(true);
                }
            }
            catch  // (  Exception ex  )
            {
                // _logger.LogError(ex, "SMTP error: server={Server}, port={Port}", serv, smtp);
                return 500;
            }
        }
        else if (Register_Email() == -1)
        {
            return -1;
        }
        else if (Register_Email() == 0)
        {
            return 0;
        }
        
        return 1;
    }
}