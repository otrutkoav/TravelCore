using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using TourCore.Application.Abstractions;
using TourCore.Application.Services.Excursions.Commands;
using TourCore.Application.Services.Excursions.Queries;
using TourCore.Contracts.Common;
using TourCore.Contracts.Services.Excursions;

namespace TourCore.Admin.Api.Controllers;

/// <summary>Справочник экскурсий.</summary>
[ApiController]
[Route("api/v1/services/excursions")]
public sealed class ExcursionsController : ControllerBase
{
    private readonly IQueryHandler<GetExcursionsQuery, PagedResponseDto<ExcursionListItemDto>> _listHandler;
    private readonly IQueryHandler<GetExcursionByIdQuery, ExcursionDto> _getByIdHandler;
    private readonly ICommandHandler<CreateExcursionCommand, ExcursionDto> _createHandler;
    private readonly ICommandHandler<UpdateExcursionCommand, ExcursionDto> _updateHandler;

    /// <summary>Подключает обработчики справочника.</summary>
    public ExcursionsController(
        IQueryHandler<GetExcursionsQuery, PagedResponseDto<ExcursionListItemDto>> listHandler,
        IQueryHandler<GetExcursionByIdQuery, ExcursionDto> getByIdHandler,
        ICommandHandler<CreateExcursionCommand, ExcursionDto> createHandler,
        ICommandHandler<UpdateExcursionCommand, ExcursionDto> updateHandler)
    {
        _listHandler = listHandler;
        _getByIdHandler = getByIdHandler;
        _createHandler = createHandler;
        _updateHandler = updateHandler;
    }

    /// <summary>Получить страницу экскурсий.</summary>
    /// <param name="query">Фильтры, сортировка и параметры страницы.</param>
    /// <returns>Записи и общее количество.</returns>
    [HttpGet]
    public async Task<IActionResult> Get(
        [FromQuery] GetExcursionsQuery query)
    {
        return Ok(await _listHandler.Handle(query, HttpContext.RequestAborted));
    }

    /// <summary>Получить запись для редактирования.</summary>
    /// <param name="id">Идентификатор записи.</param>
    /// <returns>Запись с текущей ревизией.</returns>
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(
        int id)
    {
        return Ok(await _getByIdHandler.Handle(new GetExcursionByIdQuery(id), HttpContext.RequestAborted));
    }

    /// <summary>Добавить запись в справочник.</summary>
    /// <param name="request">Данные новой записи.</param>
    /// <returns>Созданная запись.</returns>
    [HttpPost]
    public async Task<IActionResult> Create(
        [FromBody] CreateExcursionRequest request)
    {
        return Ok(await _createHandler.Handle(request.ToCommand(), HttpContext.RequestAborted));
    }

    /// <summary>Изменить запись справочника.</summary>
    /// <param name="id">Идентификатор записи.</param>
    /// <param name="request">Данные и ревизия записи.</param>
    /// <returns>Обновлённая запись.</returns>
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(
        int id,
        [FromBody] UpdateExcursionRequest request)
    {
        return Ok(await _updateHandler.Handle(request.ToCommand(id), HttpContext.RequestAborted));
    }

}
