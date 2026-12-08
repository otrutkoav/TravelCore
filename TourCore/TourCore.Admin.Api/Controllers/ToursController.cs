using Microsoft.AspNetCore.Mvc;
using TourCore.Application.Abstractions;
using TourCore.Application.Tours;
using TourCore.Contracts.Common;
using TourCore.Contracts.Tours;

namespace TourCore.Admin.Api.Controllers.Tours;

/// <summary>Управление иерархическим справочником типов туров.</summary>
[ApiController, Route("api/v1/tours/tour-types")]
public class TourTypesController : ControllerBase
{
    private readonly ICommandHandler<CreateTourTypeCommand, TourTypeDto> _create;
    private readonly ICommandHandler<UpdateTourTypeCommand, TourTypeDto> _update;
    private readonly ICommandHandler<DeleteTourTypeCommand, bool> _delete;
    private readonly IQueryHandler<GetTourTypesQuery, PagedResponseDto<TourTypeListItemDto>> _list;
    private readonly IQueryHandler<GetTourTypeByIdQuery, TourTypeDto> _get;

    /// <summary>Создаёт контроллер справочника типов туров.</summary>
    public TourTypesController(
        ICommandHandler<CreateTourTypeCommand, TourTypeDto> create,
        ICommandHandler<UpdateTourTypeCommand, TourTypeDto> update,
        ICommandHandler<DeleteTourTypeCommand, bool> delete,
        IQueryHandler<GetTourTypesQuery, PagedResponseDto<TourTypeListItemDto>> list,
        IQueryHandler<GetTourTypeByIdQuery, TourTypeDto> get
    )
    {
        _create = create;
        _update = update;
        _delete = delete;
        _list = list;
        _get = get;
    }

    /// <summary>Получить страницу типов туров.</summary><remarks>Поддерживает поиск, фильтрацию по родителю, корневым элементам и пагинацию.</remarks>
    /// <param name="request">Поиск, фильтр дерева и параметры пагинации.</param>
    /// <param name="cancellationToken">Токен отмены HTTP-запроса.</param>
    /// <returns>Страница кратких данных типов туров.</returns>
    [HttpGet]
    [ProducesResponseType(typeof(PagedResponseDto<TourTypeListItemDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Get(
        [FromQuery] GetTourTypesRequest request,
        CancellationToken cancellationToken)
    {
        return Ok(await _list.Handle(request.ToQuery(), cancellationToken));
    }

    /// <summary>Получить тип тура по идентификатору.</summary><remarks>Возвращает название, родителя и даты аудита. Ошибка: tour_type_not_found.</remarks>
    /// <param name="id">Идентификатор типа тура.</param>
    /// <param name="cancellationToken">Токен отмены HTTP-запроса.</param>
    /// <returns>Полные данные типа тура.</returns>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(TourTypeDto), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetById(int id, CancellationToken cancellationToken)
    {
        return Ok(await _get.Handle(new GetTourTypeByIdQuery(id), cancellationToken));
    }

    /// <summary>Создать тип тура.</summary><remarks>Name обязателен, уникален и содержит не более 128 символов. ParentId должен ссылаться на существующий тип.</remarks>
    /// <param name="request">Название и необязательный родитель.</param>
    /// <param name="cancellationToken">Токен отмены HTTP-запроса.</param>
    /// <returns>Созданный тип тура.</returns>
    [HttpPost]
    [ProducesResponseType(typeof(TourTypeDto), StatusCodes.Status200OK)]
    public async Task<IActionResult> Create(
        [FromBody] CreateTourTypeRequest request,
        CancellationToken cancellationToken)
    {
        return Ok(await _create.Handle(request.ToCommand(), cancellationToken));
    }

    /// <summary>Изменить тип тура.</summary><remarks>Нельзя назначить тип своим родителем или создать цикл в дереве.</remarks>
    /// <param name="id">Идентификатор типа.</param>
    /// <param name="request">Новое название и родитель.</param>
    /// <param name="cancellationToken">Токен отмены HTTP-запроса.</param>
    /// <returns>Обновлённый тип тура.</returns>
    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(TourTypeDto), StatusCodes.Status200OK)]
    public async Task<IActionResult> Update(
        int id,
        [FromBody] UpdateTourTypeRequest request,
        CancellationToken cancellationToken)
    {
        return Ok(await _update.Handle(request.ToCommand(id), cancellationToken));
    }

    /// <summary>Удалить тип тура.</summary><remarks>Тип с дочерними элементами или используемый туром удалить нельзя. При успехе возвращается 204.</remarks>
    /// <param name="id">Идентификатор типа.</param>
    /// <param name="cancellationToken">Токен отмены HTTP-запроса.</param>
    /// <returns>Пустой ответ 204.</returns>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        await _delete.Handle(new DeleteTourTypeCommand(id), cancellationToken);
        return NoContent();
    }
}

/// <summary>Управление шаблонами туров.</summary>
[ApiController, Route("api/v1/tours")]
public class ToursController : ControllerBase
{
    private readonly ICommandHandler<CreateTourCommand, TourDto> create;
    private readonly ICommandHandler<UpdateTourCommand, TourDto> update;
    private readonly ICommandHandler<DeleteTourCommand, bool> delete;
    private readonly IQueryHandler<GetToursQuery, PagedResponseDto<TourListItemDto>> list;
    private readonly IQueryHandler<GetTourByIdQuery, TourDto> get;

    public ToursController(
        ICommandHandler<CreateTourCommand, TourDto> create,
        ICommandHandler<UpdateTourCommand, TourDto> update,
        ICommandHandler<DeleteTourCommand, bool> delete,
        IQueryHandler<GetToursQuery, PagedResponseDto<TourListItemDto>> list,
        IQueryHandler<GetTourByIdQuery, TourDto> get
    )
    {
        this.create = create;
        this.update = update;
        this.delete = delete;
        this.list = list;
        this.get = get;
    }

    /// <summary>Получить страницу туров.</summary><remarks>Фильтры: Search, Status и CurrencyId. Статусы: 1 — новый, 2 — подготовленный, 3 — доступен для продажи, 4 — скрытый.</remarks>
    /// <param name="request">Фильтры и параметры пагинации.</param>
    /// <param name="cancellationToken">Токен отмены HTTP-запроса.</param>
    /// <returns>Страница кратких данных туров.</returns>
    [
        HttpGet,
        ProducesResponseType(typeof(PagedResponseDto<TourListItemDto>), StatusCodes.Status200OK)
    ]
    public async Task<IActionResult> Get(
        [FromQuery] GetToursRequest request,
        CancellationToken cancellationToken) =>
        Ok(await list.Handle(request.ToQuery(), cancellationToken));

    /// <summary>Получить тур по идентификатору.</summary><remarks>Возвращает календарь доступности, назначенные типы и форматированные HTML-поля. Ошибка: tour_not_found.</remarks>
    /// <param name="id">Идентификатор тура.</param>
    /// <param name="cancellationToken">Токен отмены HTTP-запроса.</param>
    /// <returns>Полные данные шаблона тура.</returns>
    [HttpGet("{id:int}"), ProducesResponseType(typeof(TourDto), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetById(int id, CancellationToken cancellationToken) =>
        Ok(await get.Handle(new GetTourByIdQuery(id), cancellationToken));

    /// <summary>Создать тур.</summary><remarks>DateMode 1 использует AvailableDateFrom и AvailableDateTo; DateMode 2 использует AvailableDates. CurrencyId и TourTypeIds должны существовать. Новый тур получает статус 1. HTML хранится в DescriptionHtml и BookingConditionsHtml.</remarks>
    /// <param name="request">Основные параметры, календарь, типы и описание.</param>
    /// <param name="cancellationToken">Токен отмены HTTP-запроса.</param>
    /// <returns>Созданный тур с ID от 100000000.</returns>
    [HttpPost, ProducesResponseType(typeof(TourDto), StatusCodes.Status200OK)]
    public async Task<IActionResult> Create(
        [FromBody] CreateTourRequest request,
        CancellationToken cancellationToken)
    {
        return Ok(await create.Handle(request.ToCommand(), cancellationToken));
    }

    /// <summary>Изменить тур.</summary><remarks>Полностью заменяет основные поля, статус, типы и календарь. Для режима 1 AvailableDates игнорируется; для режима 2 границы периода игнорируются.</remarks>
    /// <param name="id">Идентификатор тура.</param>
    /// <param name="request">Новое полное состояние тура.</param>
    /// <param name="cancellationToken">Токен отмены HTTP-запроса.</param>
    /// <returns>Обновлённый тур.</returns>
    [HttpPut("{id:int}"), ProducesResponseType(typeof(TourDto), StatusCodes.Status200OK)]
    public async Task<IActionResult> Update(
        int id,
        [FromBody] UpdateTourRequest request,
        CancellationToken cancellationToken)
    {
        return Ok(await update.Handle(request.ToCommand(id), cancellationToken));
    }

    /// <summary>Удалить тур.</summary><remarks>Удаляет шаблон, конкретные доступные даты и связи с типами. При успехе возвращается 204.</remarks>
    /// <param name="id">Идентификатор тура.</param>
    /// <param name="expectedRevision">Ревизия тура, прочитанная клиентом.</param>
    /// <param name="cancellationToken">Токен отмены HTTP-запроса.</param>
    /// <returns>Пустой ответ 204.</returns>
    [HttpDelete("{id:int}"), ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Delete(
        int id,
        [FromQuery] long expectedRevision,
        CancellationToken cancellationToken)
    {
        await delete.Handle(new DeleteTourCommand(id, expectedRevision), cancellationToken);
        return NoContent();
    }
}
