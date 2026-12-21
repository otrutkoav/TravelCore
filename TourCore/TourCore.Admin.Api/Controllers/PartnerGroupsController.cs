using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using TourCore.Application.Abstractions;
using TourCore.Application.Partners.Commands;
using TourCore.Application.Partners.Queries;
using TourCore.Contracts.Common;
using TourCore.Contracts.Partners;

namespace TourCore.Admin.Api.Controllers;

/// <summary>Справочник групп партнёров.</summary>
[ApiController]
[Route("api/v1/services/partner-groups")]
public sealed class PartnerGroupsController : ControllerBase
{
    private readonly IQueryHandler<GetPartnerGroupsQuery, PagedResponseDto<PartnerGroupDto>> _listHandler;
    private readonly IQueryHandler<GetPartnerGroupByIdQuery, PartnerGroupDto> _getByIdHandler;
    private readonly ICommandHandler<CreatePartnerGroupCommand, PartnerGroupDto> _createHandler;
    private readonly ICommandHandler<UpdatePartnerGroupCommand, PartnerGroupDto> _updateHandler;

    /// <summary>Подключает обработчики справочника.</summary>
    public PartnerGroupsController(
        IQueryHandler<GetPartnerGroupsQuery, PagedResponseDto<PartnerGroupDto>> listHandler,
        IQueryHandler<GetPartnerGroupByIdQuery, PartnerGroupDto> getByIdHandler,
        ICommandHandler<CreatePartnerGroupCommand, PartnerGroupDto> createHandler,
        ICommandHandler<UpdatePartnerGroupCommand, PartnerGroupDto> updateHandler)
    {
        _listHandler = listHandler;
        _getByIdHandler = getByIdHandler;
        _createHandler = createHandler;
        _updateHandler = updateHandler;
    }

    /// <summary>Получить страницу групп партнёров.</summary>
    /// <param name="query">Фильтры, сортировка и параметры страницы.</param>
    /// <returns>Записи и общее количество.</returns>
    [HttpGet]
    public async Task<IActionResult> Get(
        [FromQuery] GetPartnerGroupsQuery query)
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
        return Ok(await _getByIdHandler.Handle(new GetPartnerGroupByIdQuery(id), HttpContext.RequestAborted));
    }

    /// <summary>Добавить запись в справочник.</summary>
    /// <param name="request">Данные новой записи.</param>
    /// <returns>Созданная запись.</returns>
    [HttpPost]
    public async Task<IActionResult> Create(
        [FromBody] CreatePartnerGroupRequest request)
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
        [FromBody] UpdatePartnerGroupRequest request)
    {
        return Ok(await _updateHandler.Handle(request.ToCommand(id), HttpContext.RequestAborted));
    }

}
