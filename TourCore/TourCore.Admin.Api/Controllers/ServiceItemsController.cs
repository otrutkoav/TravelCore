using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using TourCore.Application.Abstractions;
using TourCore.Application.Services.ServiceItems.Commands;
using TourCore.Application.Services.ServiceItems.Queries;
using TourCore.Contracts.Common;
using TourCore.Contracts.Services.ServiceItems;

namespace TourCore.Admin.Api.Controllers;

/// <summary>Справочник услуг.</summary>
[ApiController]
[Route("api/v1/services/service-items")]
public sealed class ServiceItemsController : ControllerBase
{
    private readonly IQueryHandler<GetServiceItemsQuery, PagedResponseDto<ServiceItemDto>> _listHandler;
    private readonly IQueryHandler<GetServiceItemByIdQuery, ServiceItemDto> _getByIdHandler;
    private readonly ICommandHandler<CreateServiceItemCommand, ServiceItemDto> _createHandler;
    private readonly ICommandHandler<UpdateServiceItemCommand, ServiceItemDto> _updateHandler;

    /// <summary>Подключает обработчики справочника.</summary>
    public ServiceItemsController(
        IQueryHandler<GetServiceItemsQuery, PagedResponseDto<ServiceItemDto>> listHandler,
        IQueryHandler<GetServiceItemByIdQuery, ServiceItemDto> getByIdHandler,
        ICommandHandler<CreateServiceItemCommand, ServiceItemDto> createHandler,
        ICommandHandler<UpdateServiceItemCommand, ServiceItemDto> updateHandler)
    {
        _listHandler = listHandler;
        _getByIdHandler = getByIdHandler;
        _createHandler = createHandler;
        _updateHandler = updateHandler;
    }

    /// <summary>Получить страницу услуг.</summary>
    /// <param name="request">Фильтры, сортировка и параметры страницы.</param>
    /// <returns>Страница записей и общее количество.</returns>
    [HttpGet]
    public async Task<IActionResult> Get(
        [FromQuery] GetServiceItemsRequest request)
    {
        return Ok(await _listHandler.Handle(request.ToQuery(), HttpContext.RequestAborted));
    }

    /// <summary>Получить запись для редактирования.</summary>
    /// <param name="id">Идентификатор записи.</param>
    /// <returns>Актуальная запись.</returns>
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(
        int id)
    {
        return Ok(await _getByIdHandler.Handle(new GetServiceItemByIdQuery(id), HttpContext.RequestAborted));
    }

    /// <summary>Добавить запись в справочник.</summary>
    /// <param name="request">Входные данные операции.</param>
    /// <returns>Созданная запись и ссылка на неё.</returns>
    [HttpPost]
    public async Task<IActionResult> Create(
        [FromBody] CreateServiceItemRequest request)
    {
        return Ok(await _createHandler.Handle(request.ToCommand(), HttpContext.RequestAborted));
    }

    /// <summary>Изменить запись справочника.</summary>
    /// <param name="id">Идентификатор записи.</param>
    /// <param name="request">Входные данные операции.</param>
    /// <returns>Актуальная запись.</returns>
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(
        int id,
        [FromBody] UpdateServiceItemRequest request)
    {
        return Ok(await _updateHandler.Handle(request.ToCommand(id), HttpContext.RequestAborted));
    }

}
