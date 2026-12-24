using Microsoft.AspNetCore.Mvc;
using System.Security.Cryptography;
using MailKit;
using MimeKit;
using MailKit.Net.Smtp;
using MailKit.Security;
using Npgsql;
using ru_message.Shared.Models;

namespace ru_message.Server.Controllers;

[ApiController]
[Route("api/Register")]
public class Register : ControllerBase
{
    private readonly IdbConnect _idbConnect;
    private readonly IGetCode _getCode;
    private readonly IData _iData;
    private readonly ICode _iCode;
    private readonly IRegData _regData;

    public Register(IdbConnect idbConnect, IGetCode getCode, IData iData, ICode iCode, IRegData regData)
    {
        _idbConnect = idbConnect;
        _getCode = getCode;
        _iData = iData;
        _iCode = iCode;
        _regData = regData;
    }

    [HttpPost("get_code")]
    public async Task<IActionResult> return_code([FromBody] ConfPasswd confPasswd)
    {
        if (confPasswd?.scoped_Data == null || string.IsNullOrEmpty(confPasswd.scoped_Data.Login)
            || string.IsNullOrEmpty(confPasswd.scoped_Data.Password) || string.IsNullOrEmpty(confPasswd.rpasswd))
        {
            return BadRequest("Некорректные данные. Повторите попытку еще раз");
        }
        
        var scoped_Data = confPasswd.scoped_Data;
        var verify_2 = _iData.Valid_Password(scoped_Data, confPasswd.rpasswd);
        Exception exception = new NpgsqlException();

        if (verify_2 == 0) return StatusCode(422, "Пароли не совпадают");
        else if (verify_2 == -1) return StatusCode(422, "Пароль должен содержать 8-16 символов");
        else if (verify_2 == 500) return BadRequest("Ошибка подключения");

        scoped_Data.Code = _iCode.GenerateCode();
        var verify = await _getCode.get_code(scoped_Data);

        if (verify == 0) return BadRequest("Логин не может быть пустым");
        else if (verify == -1) return BadRequest("Невалидный логин");
        else if (verify == -2) return Conflict("Аккаунт уже зарегистрирован");
        else if (verify == 500) return BadRequest($"Ошибка подключения");

        await _idbConnect.dbConnAsync(scoped_Data);
        
        return Ok();
    }

    [HttpPost("verify_code")]
    public async Task<IActionResult> verify_code([FromBody] Scoped_Data scoped_Data)
    {
        var verify = await _idbConnect.verify_code(scoped_Data);

        if (verify == 1)
        {
            return Ok();
        }
        else if (verify == 0)
        {
            scoped_Data.Code = null;
            return BadRequest("Неверный код. Код придет повторно через ");
        }
        else if (verify == -1)
        {
            scoped_Data.Code = null;
            return BadRequest("Время ожидания истекло. Запросите {{resend}} подтверждения");
        }
        return StatusCode(500, "Server Error");
    }

    [HttpPost("resend_code")]
    public async Task<IActionResult> resend_code([FromBody] Scoped_Data? scoped_Data)
    {
        if (string.IsNullOrEmpty(scoped_Data?.Login))
            return BadRequest("Логин не передан");

        var existing = await _idbConnect.get_data(scoped_Data.Login);
        if (string.IsNullOrEmpty(existing.Password))
            return BadRequest("Сессия истекла. Пройдите регистрацию заново");

        var verify = await _getCode.get_code(scoped_Data);
        if (verify == 0) return BadRequest("Логин не может быть пустым");
        if (verify == -1) return BadRequest("Невалидный логин");
        if (verify == -2) return Conflict("Аккаунт уже зарегистрирован");
        if (verify == 500) return BadRequest("Ошибка отправки письма");

        if (!await _idbConnect.UpdateResendCode(scoped_Data))
            return BadRequest("Сессия истекла. Пройдите регистрацию заново");

        return Ok();
    }

    [HttpPost("finish_registration")]
    public async Task<IActionResult> finish_registration([FromForm] RegRequest request)
    {
        if (string.IsNullOrEmpty(request.Login))
        {
            return BadRequest("Логин не передан");
        }

        var data = await _idbConnect.get_data(request.Login);

        if (string.IsNullOrEmpty(data.Password))
        {
            return BadRequest("Сессия истекла. Пройдите регистрацию заново");
        }
        if (!data.Verify)
        {
            return BadRequest("Подтвердите вход");
        }

        bool isEmail = request.Login.Contains('@');
        
        var newUser = new Use_Data
        {
            Name = request.Name ?? "", // +
            Email = isEmail ? request.Login : null, // +
            PhoneNumber = isEmail ? null : request.Login, // +
            Username = _regData.reg_username(),
            User_Id = _regData.regUserid(),
            Password = data.Password,
            Create_Account = DateTimeOffset.UtcNow,
            Confirm_Conditions = true,
            User_Photo = await _regData.urlphoto(request)
        };

        await _idbConnect.dbRegConnAsync(newUser);

        return Ok();
    }
}