using Microsoft.AspNetCore.Mvc;
using TourCore.Application.Abstractions;
using TourCore.Application.Services.HotelExtras.Commands;
using TourCore.Application.Services.HotelExtras.Queries;
using TourCore.Contracts.Common;
using TourCore.Contracts.Services.HotelExtras;

namespace TourCore.Admin.Api.Controllers;

/// <summary>Предложение дополнительной услуги отеля.</summary>
[ApiController]
[Route("api/v1/services/hotel-extra-offers")]
public sealed class HotelExtraOffersController : ControllerBase
{
    private readonly IQueryHandler<GetHotelExtraOffersQuery, PagedResponseDto<HotelExtraOfferDto>> _listHandler;
    private readonly IQueryHandler<GetHotelExtraOfferQuery, HotelExtraOfferDto> _getByIdHandler;
    private readonly ICommandHandler<CreateHotelExtraOfferCommand, HotelExtraOfferDto> _createHandler;
    private readonly ICommandHandler<UpdateHotelExtraOfferCommand, HotelExtraOfferDto> _updateHandler;

    /// <summary>Подключает обработчики справочника.</summary>
    public HotelExtraOffersController(
        IQueryHandler<GetHotelExtraOffersQuery, PagedResponseDto<HotelExtraOfferDto>> listHandler,
        IQueryHandler<GetHotelExtraOfferQuery, HotelExtraOfferDto> getByIdHandler,
        ICommandHandler<CreateHotelExtraOfferCommand, HotelExtraOfferDto> createHandler,
        ICommandHandler<UpdateHotelExtraOfferCommand, HotelExtraOfferDto> updateHandler)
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
    public async Task<IActionResult> Get([FromQuery] GetHotelExtraOffersRequest request)
    {
        return Ok(await _listHandler.Handle(request.ToQuery(), HttpContext.RequestAborted));
    }

    /// <summary>Прочитать запись.</summary>
    /// <param name="id">Идентификатор записи.</param>
    /// <returns>Актуальная запись.</returns>
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        return Ok(await _getByIdHandler.Handle(new GetHotelExtraOfferQuery(id), HttpContext.RequestAborted));
    }

    /// <summary>Создать запись.</summary>
    /// <param name="request">Входные данные операции.</param>
    /// <returns>Созданная запись и ссылка на неё.</returns>
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateHotelExtraOfferRequest request)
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
    public async Task<IActionResult> Update(int id, [FromBody] UpdateHotelExtraOfferRequest request)
    {
        return Ok(await _updateHandler.Handle(request.ToCommand(id), HttpContext.RequestAborted));
    }
}
