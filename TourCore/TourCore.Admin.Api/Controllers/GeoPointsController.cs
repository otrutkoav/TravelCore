using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using TourCore.Application.Abstractions;
using TourCore.Application.Geography.GeoPoints.Commands;
using TourCore.Application.Geography.GeoPoints.Queries;
using TourCore.Contracts.Common;
using TourCore.Contracts.Geography.GeoPoints;

namespace TourCore.Admin.Api.Controllers;

/// <summary>Справочник геоточек.</summary>
[ApiController]
[Route("api/v1/geography/geo-points")]
public sealed class GeoPointsController : ControllerBase
{
    private readonly IQueryHandler<GetGeoPointsQuery, PagedResponseDto<GeoPointListItemDto>> _listHandler;
    private readonly IQueryHandler<GetGeoPointByIdQuery, GeoPointDto> _getByIdHandler;
    private readonly ICommandHandler<CreateGeoPointCommand, GeoPointDto> _createHandler;
    private readonly ICommandHandler<UpdateGeoPointCommand, GeoPointDto> _updateHandler;
    private readonly ICommandHandler<DeleteGeoPointCommand, bool> _deleteHandler;

    /// <summary>Подключает обработчики справочника.</summary>
    public GeoPointsController(
        IQueryHandler<GetGeoPointsQuery, PagedResponseDto<GeoPointListItemDto>> listHandler,
        IQueryHandler<GetGeoPointByIdQuery, GeoPointDto> getByIdHandler,
        ICommandHandler<CreateGeoPointCommand, GeoPointDto> createHandler,
        ICommandHandler<UpdateGeoPointCommand, GeoPointDto> updateHandler,
        ICommandHandler<DeleteGeoPointCommand, bool> deleteHandler)
    {
        _listHandler = listHandler;
        _getByIdHandler = getByIdHandler;
        _createHandler = createHandler;
        _updateHandler = updateHandler;
        _deleteHandler = deleteHandler;
    }

    /// <summary>Получить страницу геоточек.</summary>
    /// <param name="query">Фильтры, сортировка и параметры страницы.</param>
    /// <returns>Записи и общее количество.</returns>
    [HttpGet]
    public async Task<IActionResult> Get(
        [FromQuery] GetGeoPointsQuery query)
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
        return Ok(await _getByIdHandler.Handle(new GetGeoPointByIdQuery(id), HttpContext.RequestAborted));
    }

    /// <summary>Добавить запись в справочник.</summary>
    /// <param name="request">Данные новой записи.</param>
    /// <returns>Созданная запись.</returns>
    [HttpPost]
    public async Task<IActionResult> Create(
        [FromBody] CreateGeoPointRequest request)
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
        [FromBody] UpdateGeoPointRequest request)
    {
        return Ok(await _updateHandler.Handle(request.ToCommand(id), HttpContext.RequestAborted));
    }

    /// <summary>Удалить запись справочника.</summary>
    /// <param name="id">Идентификатор записи.</param>
    /// <param name="revision">Ревизия записи.</param>
    /// <returns>Статус 204 после удаления.</returns>
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(
        int id,
        [FromQuery] long revision)
    {
        await _deleteHandler.Handle(new DeleteGeoPointCommand(id, revision), HttpContext.RequestAborted);
        return NoContent();
    }
}
