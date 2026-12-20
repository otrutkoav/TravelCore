using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using TourCore.Application.Abstractions;
using TourCore.Application.Geography.GeoPointClasses.Commands;
using TourCore.Application.Geography.GeoPointClasses.Queries;
using TourCore.Contracts.Common;
using TourCore.Contracts.Geography.GeoPointClasses;

namespace TourCore.Admin.Api.Controllers;

/// <summary>Справочник классов геоточек.</summary>
[ApiController]
[Route("api/v1/geography/geo-point-classes")]
public sealed class GeoPointClassesController : ControllerBase
{
    private readonly IQueryHandler<GetGeoPointClassesQuery, PagedResponseDto<GeoPointClassListItemDto>> _listHandler;
    private readonly IQueryHandler<GetGeoPointClassByIdQuery, GeoPointClassDto> _getByIdHandler;
    private readonly ICommandHandler<CreateGeoPointClassCommand, GeoPointClassDto> _createHandler;
    private readonly ICommandHandler<UpdateGeoPointClassCommand, GeoPointClassDto> _updateHandler;
    private readonly ICommandHandler<DeleteGeoPointClassCommand, bool> _deleteHandler;

    /// <summary>Подключает обработчики справочника.</summary>
    public GeoPointClassesController(
        IQueryHandler<GetGeoPointClassesQuery, PagedResponseDto<GeoPointClassListItemDto>> listHandler,
        IQueryHandler<GetGeoPointClassByIdQuery, GeoPointClassDto> getByIdHandler,
        ICommandHandler<CreateGeoPointClassCommand, GeoPointClassDto> createHandler,
        ICommandHandler<UpdateGeoPointClassCommand, GeoPointClassDto> updateHandler,
        ICommandHandler<DeleteGeoPointClassCommand, bool> deleteHandler)
    {
        _listHandler = listHandler;
        _getByIdHandler = getByIdHandler;
        _createHandler = createHandler;
        _updateHandler = updateHandler;
        _deleteHandler = deleteHandler;
    }

    /// <summary>Получить страницу классов геоточек.</summary>
    /// <param name="query">Фильтры, сортировка и параметры страницы.</param>
    /// <returns>Записи и общее количество.</returns>
    [HttpGet]
    public async Task<IActionResult> Get(
        [FromQuery] GetGeoPointClassesQuery query)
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
        return Ok(await _getByIdHandler.Handle(new GetGeoPointClassByIdQuery(id), HttpContext.RequestAborted));
    }

    /// <summary>Добавить запись в справочник.</summary>
    /// <param name="request">Данные новой записи.</param>
    /// <returns>Созданная запись.</returns>
    [HttpPost]
    public async Task<IActionResult> Create(
        [FromBody] CreateGeoPointClassRequest request)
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
        [FromBody] UpdateGeoPointClassRequest request)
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
        await _deleteHandler.Handle(new DeleteGeoPointClassCommand(id, revision), HttpContext.RequestAborted);
        return NoContent();
    }
}
