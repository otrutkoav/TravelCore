using Microsoft.AspNetCore.Mvc;
using TourCore.Application.Abstractions;
using TourCore.Application.Services.HotelExtras.Commands;
using TourCore.Application.Services.HotelExtras.Queries;
using TourCore.Contracts.Common;
using TourCore.Contracts.Services.HotelExtras;

namespace TourCore.Admin.Api.Controllers;

/// <summary>Вид дополнительной услуги отеля.</summary>
[ApiController]
[Route("api/v1/services/hotel-extra-types")]
public sealed class HotelExtraTypesController : ControllerBase
{
    private readonly IQueryHandler<GetHotelExtraTypesQuery, PagedResponseDto<HotelExtraTypeDto>> _listHandler;
    private readonly IQueryHandler<GetHotelExtraTypeQuery, HotelExtraTypeDto> _getByIdHandler;
    private readonly ICommandHandler<CreateHotelExtraTypeCommand, HotelExtraTypeDto> _createHandler;
    private readonly ICommandHandler<UpdateHotelExtraTypeCommand, HotelExtraTypeDto> _updateHandler;

    /// <summary>Подключает обработчики справочника.</summary>
    public HotelExtraTypesController(
        IQueryHandler<GetHotelExtraTypesQuery, PagedResponseDto<HotelExtraTypeDto>> listHandler,
        IQueryHandler<GetHotelExtraTypeQuery, HotelExtraTypeDto> getByIdHandler,
        ICommandHandler<CreateHotelExtraTypeCommand, HotelExtraTypeDto> createHandler,
        ICommandHandler<UpdateHotelExtraTypeCommand, HotelExtraTypeDto> updateHandler)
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
    public async Task<IActionResult> Get([FromQuery] GetHotelExtraTypesRequest request)
    {
        return Ok(await _listHandler.Handle(request.ToQuery(), HttpContext.RequestAborted));
    }

    /// <summary>Прочитать запись.</summary>
    /// <param name="id">Идентификатор записи.</param>
    /// <returns>Актуальная запись.</returns>
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        return Ok(await _getByIdHandler.Handle(new GetHotelExtraTypeQuery(id), HttpContext.RequestAborted));
    }

    /// <summary>Создать запись.</summary>
    /// <param name="request">Входные данные операции.</param>
    /// <returns>Созданная запись и ссылка на неё.</returns>
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateHotelExtraTypeRequest request)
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
    public async Task<IActionResult> Update(int id, [FromBody] UpdateHotelExtraTypeRequest request)
    {
        return Ok(await _updateHandler.Handle(request.ToCommand(id), HttpContext.RequestAborted));
    }
}
