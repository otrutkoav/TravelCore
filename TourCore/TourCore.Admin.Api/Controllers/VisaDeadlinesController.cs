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
    private readonly IQueryHandler<GetVisaDeadlinesQuery, PagedResponseDto<VisaDeadlineDto>> _listHandler;
    private readonly IQueryHandler<GetVisaDeadlineQuery, VisaDeadlineDto> _getByIdHandler;
    private readonly ICommandHandler<CreateVisaDeadlineCommand, VisaDeadlineDto> _createHandler;
    private readonly ICommandHandler<UpdateVisaDeadlineCommand, VisaDeadlineDto> _updateHandler;

    /// <summary>Подключает обработчики справочника.</summary>
    public VisaDeadlinesController(
        IQueryHandler<GetVisaDeadlinesQuery, PagedResponseDto<VisaDeadlineDto>> listHandler,
        IQueryHandler<GetVisaDeadlineQuery, VisaDeadlineDto> getByIdHandler,
        ICommandHandler<CreateVisaDeadlineCommand, VisaDeadlineDto> createHandler,
        ICommandHandler<UpdateVisaDeadlineCommand, VisaDeadlineDto> updateHandler)
    {
        _listHandler = listHandler;
        _getByIdHandler = getByIdHandler;
        _createHandler = createHandler;
        _updateHandler = updateHandler;
    }

    /// <summary>Получить страницу справочника.</summary>
    /// <param name="request">Фильтры, сортировка и параметры страницы.</param>
    /// <returns>Страница записей и общее количество.</returns>
    [HttpGet]
    public async Task<IActionResult> Get([FromQuery] GetVisaDeadlinesRequest request)
    {
        return Ok(await _listHandler.Handle(request.ToQuery(), HttpContext.RequestAborted));
    }

    /// <summary>Прочитать запись.</summary>
    /// <param name="id">Идентификатор записи.</param>
    /// <returns>Актуальная запись.</returns>
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        return Ok(await _getByIdHandler.Handle(new GetVisaDeadlineQuery(id), HttpContext.RequestAborted));
    }

    /// <summary>Создать запись.</summary>
    /// <param name="request">Входные данные операции.</param>
    /// <returns>Созданная запись и ссылка на неё.</returns>
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateVisaDeadlineRequest request)
    {
        var result = await _createHandler.Handle(request.ToCommand(), HttpContext.RequestAborted);
        return CreatedAtAction(nameof(GetById), new
        {
            id = result.Id
        }, result);
    }

    /// <summary>Изменить запись с проверкой ревизии.</summary>
    /// <param name="id">Идентификатор записи.</param>
    /// <param name="request">Входные данные операции.</param>
    /// <returns>Актуальная запись.</returns>
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateVisaDeadlineRequest request)
    {
        return Ok(await _updateHandler.Handle(request.ToCommand(id), HttpContext.RequestAborted));
    }
}
