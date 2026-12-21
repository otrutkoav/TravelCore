using Microsoft.AspNetCore.Mvc;
using TourCore.Application.Abstractions;
using TourCore.Application.Services.Visas.Commands;
using TourCore.Application.Services.Visas.Queries;
using TourCore.Contracts.Common;
using TourCore.Contracts.Services.Visas;

namespace TourCore.Admin.Api.Controllers;

/// <summary>Визовый документ.</summary>
[ApiController]
[Route("api/v1/services/visa-documents")]
public sealed class VisaDocumentsController : ControllerBase
{
    private readonly IQueryHandler<GetVisaDocumentsQuery, PagedResponseDto<VisaDocumentDto>> _list;
    private readonly IQueryHandler<GetVisaDocumentQuery, VisaDocumentDto> _read;
    private readonly ICommandHandler<SaveVisaDocumentCommand, VisaDocumentDto> _save;

    /// <summary>Подключает обработчики справочника.</summary>
    public VisaDocumentsController(
        IQueryHandler<GetVisaDocumentsQuery, PagedResponseDto<VisaDocumentDto>> list,
        IQueryHandler<GetVisaDocumentQuery, VisaDocumentDto> read,
        ICommandHandler<SaveVisaDocumentCommand, VisaDocumentDto> save)
    {
        _list = list;
        _read = read;
        _save = save;
    }

    /// <summary>Получить страницу справочника.</summary>
    [HttpGet]
    public async Task<IActionResult> Get([FromQuery] GetVisaDocumentsQuery query)
    {
        return Ok(await _list.Handle(query, HttpContext.RequestAborted));
    }

    /// <summary>Прочитать запись.</summary>
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        return Ok(await _read.Handle(new GetVisaDocumentQuery(id), HttpContext.RequestAborted));
    }

    /// <summary>Создать запись.</summary>
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] SaveVisaDocumentRequest request)
    {
        var result = await _save.Handle(new SaveVisaDocumentCommand(null, request), HttpContext.RequestAborted);
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
    }

    /// <summary>Изменить запись с проверкой ревизии.</summary>
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] SaveVisaDocumentRequest request)
    {
        return Ok(await _save.Handle(new SaveVisaDocumentCommand(id, request), HttpContext.RequestAborted));
    }
}
