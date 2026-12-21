using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using TourCore.Admin.Api.Controllers;
using TourCore.Application.Abstractions;
using TourCore.Application.Common.Exceptions;
using TourCore.Application.Services.ServiceTypes.Commands;
using TourCore.Application.Services.ServiceTypes.Queries;
using TourCore.Contracts.Common;
using TourCore.Contracts.Services.ServiceTypes;

namespace TourCore.Admin.Api.Controllers.Services
{
    /// <summary>
    /// Контроллер для работы с типами услуг.
    /// </summary>
    [ApiController]
    [Route("api/v1/services/service-types")]
    public class ServiceTypesController : ControllerBase
    {
        private readonly ICommandHandler<CreateServiceTypeCommand, ServiceTypeDto> _createHandler;
        private readonly ICommandHandler<UpdateServiceTypeCommand, ServiceTypeDto> _updateHandler;
        private readonly ICommandHandler<DeleteServiceTypeCommand, bool> _deleteHandler;
        private readonly IQueryHandler<GetServiceTypesQuery, PagedResponseDto<ServiceTypeListItemDto>> _listHandler;
        private readonly IQueryHandler<GetServiceTypeByIdQuery, ServiceTypeDto> _getByIdHandler;

        /// <summary>Создает экземпляр контроллера типов услуг.</summary>
        /// <param name="createHandler">Обработчик создания типа услуги.</param>
        /// <param name="updateHandler">Обработчик обновления типа услуги.</param>
        /// <param name="deleteHandler">Обработчик удаления типа услуги.</param>
        /// <param name="listHandler">Обработчик получения списка типов услуг.</param>
        /// <param name="getByIdHandler">Обработчик получения типа услуги по идентификатору.</param>
        public ServiceTypesController(
            ICommandHandler<CreateServiceTypeCommand, ServiceTypeDto> createHandler,
            ICommandHandler<UpdateServiceTypeCommand, ServiceTypeDto> updateHandler,
            ICommandHandler<DeleteServiceTypeCommand, bool> deleteHandler,
            IQueryHandler<GetServiceTypesQuery, PagedResponseDto<ServiceTypeListItemDto>> listHandler,
            IQueryHandler<GetServiceTypeByIdQuery, ServiceTypeDto> getByIdHandler)
        {
            _createHandler = createHandler;
            _updateHandler = updateHandler;
            _deleteHandler = deleteHandler;
            _listHandler = listHandler;
            _getByIdHandler = getByIdHandler;
        }

        /// <summary>Получить список типов услуг.</summary>
        /// <remarks>
        /// Возвращает страницу справочника типов услуг с поддержкой фильтрации, пагинации и сортировки.
        ///
        /// Фильтрация:
        /// - query.filter.search — поиск по названию, английскому названию и коду;
        /// - query.filter.isDuration — отбор типов услуг по наличию продолжительности;
        /// - query.filter.isRoute — отбор маршрутных или немаршрутных типов услуг.
        /// - query.filter.isSystem — отбор базовых или пользовательских классов.
        ///
        /// Пагинация:
        /// - query.page — номер страницы. Минимальное значение: 1. По умолчанию: 1;
        /// - query.pageSize — размер страницы. По умолчанию: 20. Максимальное значение: 100.
        ///
        /// Сортировка:
        /// - query.sortBy — поле сортировки;
        /// - query.sortDirection — направление: 0 — по возрастанию, 1 — по убыванию.
        ///
        /// Поля сортировки — id, name, nameEn, code, isDuration, isRoute, isSystem, storageKind, routePointMode.
        /// </remarks>
        /// <param name="query">Параметры фильтрации, пагинации и сортировки.</param>
        /// <returns>Страница типов услуг.</returns>
        [HttpGet]
        public async Task<IActionResult> Get([FromQuery] GetServiceTypesQuery query)
        {
            return Ok(await _listHandler.Handle(query ?? new GetServiceTypesQuery(), HttpContext.RequestAborted));
        }

        /// <summary>Получить тип услуги по идентификатору.</summary>
        /// <remarks>
        /// Возвращает полные данные типа услуги для просмотра или редактирования.
        /// Если запись не существует, возвращается ошибка service_type_not_found.
        /// </remarks>
        /// <param name="id">Идентификатор типа услуги.</param>
        /// <returns>Данные типа услуги.</returns>
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            return Ok(await _getByIdHandler.Handle(new GetServiceTypeByIdQuery(id), HttpContext.RequestAborted));
        }

        /// <summary>Создать тип услуги.</summary>
        /// <remarks>
        /// Добавляет новый тип услуги в справочник.
        ///
        /// Поля запроса:
        /// - name — обязательное название, не более 50 символов;
        /// - nameEn — необязательное английское название, не более 50 символов;
        /// - code — необязательный уникальный код, не более 10 символов; нормализуется в верхний регистр;
        /// - isDuration — имеет ли услуга продолжительность;
        /// - isRoute — является ли услуга маршрутной.
        /// </remarks>
        /// <param name="request">Данные нового типа услуги.</param>
        /// <returns>Созданный тип услуги.</returns>
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateServiceTypeRequest request)
        {
            return Ok(await _createHandler.Handle(request.ToCommand(), HttpContext.RequestAborted));
        }

        /// <summary>Обновить тип услуги.</summary>
        /// <remarks>
        /// Полностью обновляет основные параметры существующего типа услуги.
        /// Идентификатор берется из маршрута; значение id из тела запроса не используется.
        /// Ограничения полей совпадают с методом создания, а code должен оставаться уникальным.
        /// </remarks>
        /// <param name="id">Идентификатор изменяемого типа услуги.</param>
        /// <param name="request">Новые данные типа услуги.</param>
        /// <returns>Обновленный тип услуги.</returns>
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateServiceTypeRequest request)
        {
            return Ok(await _updateHandler.Handle(request.ToCommand(id), HttpContext.RequestAborted));
        }

        /// <summary>Удалить тип услуги.</summary>
        /// <remarks>
        /// Физически удаляет тип услуги из справочника и при успехе возвращает 204 No Content.
        /// Если запись не существует, возвращается ошибка service_type_not_found.
        /// Используемый другими сущностями тип услуги не удаляется при наличии ограничивающих внешних ключей.
        /// </remarks>
        /// <param name="id">Идентификатор удаляемого типа услуги.</param>
        /// <param name="revision">Ревизия, прочитанная клиентом.</param>
        /// <returns>Пустой ответ со статусом 204.</returns>
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id, [FromQuery] long? revision = null)
        {
            await _deleteHandler.Handle(new DeleteServiceTypeCommand(id, revision), HttpContext.RequestAborted);
            return NoContent();
        }
    }
}
