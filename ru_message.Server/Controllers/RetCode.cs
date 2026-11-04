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
[Route("api/RetCode")]
public class RetCodeController : ControllerBase
{
    private readonly IdbConnect _idbConnect;
    private readonly IGetCode _getCode;
    private readonly IData _iData;
    private readonly ICode _iCode;

    public RetCodeController(IdbConnect idbConnect, IGetCode getCode, IData iData, ICode iCode)
    {
        _idbConnect = idbConnect;
        _getCode = getCode;
        _iData = iData;
        _iCode = iCode;
    }

    [HttpPost("get_code")]
    public async Task<IActionResult> return_code([FromBody] Scoped_Data scoped_Data)
    {
        var verify_2 = _iData.Valid_Password(scoped_Data);
        Exception exception = new NpgsqlException();

        if (verify_2 == 0) return StatusCode(422, "Пароли не совпадают");
        else if (verify_2 == -1) return StatusCode(422, "Пароль должен содержать 8-16 символов");
        else if (verify_2 == 500) return BadRequest("Ошибка подключения");

        scoped_Data.Code = _iCode.GenerateCode();
        var verify = await _getCode.get_code(scoped_Data);

        if (verify == 0) return BadRequest("Логин не может быть пустым");
        else if (verify == -1)  return BadRequest("Невалидный логин");
        else if (verify == 500) return BadRequest($"Ошибка подключения");

        await _idbConnect.dbConnAsync(scoped_Data);
        
        return Ok();
    }

    [HttpPost("verify_code")]
    public async Task<IActionResult> verify_code([FromBody] Scoped_Data scoped_Data)
    {
        var verify = await _idbConnect.verify_code(scoped_Data.Code);

        if (verify == 1)
        {
            await _idbConnect.dbConnAsync(scoped_Data);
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
}