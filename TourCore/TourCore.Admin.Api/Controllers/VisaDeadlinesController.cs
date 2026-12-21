using Microsoft.AspNetCore.Mvc;
using TourCore.Application.Abstractions;
using TourCore.Application.Services.Visas.Commands;
using TourCore.Application.Services.Visas.Queries;
using TourCore.Contracts.Common;
using TourCore.Contracts.Services.Visas;

namespace TourCore.Admin.Api.Controllers;

/// <summary>Срок подачи документов.</summary>
[ApiController]
[Route("api/v1/services/visa-deadlines")]
public sealed class VisaDeadlinesController : ControllerBase
{
    private readonly IQueryHandler<GetVisaDeadlinesQuery, PagedResponseDto<VisaDeadlineDto>> _list;
    private readonly IQueryHandler<GetVisaDeadlineQuery, VisaDeadlineDto> _read;
    private readonly ICommandHandler<SaveVisaDeadlineCommand, VisaDeadlineDto> _save;

    /// <summary>Подключает обработчики справочника.</summary>
    public VisaDeadlinesController(
        IQueryHandler<GetVisaDeadlinesQuery, PagedResponseDto<VisaDeadlineDto>> list,
        IQueryHandler<GetVisaDeadlineQuery, VisaDeadlineDto> read,
        ICommandHandler<SaveVisaDeadlineCommand, VisaDeadlineDto> save)
    {
        _list = list;
        _read = read;
        _save = save;
    }

    /// <summary>Получить страницу справочника.</summary>
    [HttpGet]
    public async Task<IActionResult> Get([FromQuery] GetVisaDeadlinesQuery query)
    {
        return Ok(await _list.Handle(query, HttpContext.RequestAborted));
    }

    /// <summary>Прочитать запись.</summary>
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        return Ok(await _read.Handle(new GetVisaDeadlineQuery(id), HttpContext.RequestAborted));
    }

    /// <summary>Создать запись.</summary>
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] SaveVisaDeadlineRequest request)
    {
        var result = await _save.Handle(new SaveVisaDeadlineCommand(null, request), HttpContext.RequestAborted);
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
    }

    /// <summary>Изменить запись с проверкой ревизии.</summary>
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] SaveVisaDeadlineRequest request)
    {
        return Ok(await _save.Handle(new SaveVisaDeadlineCommand(id, request), HttpContext.RequestAborted));
    }
}
