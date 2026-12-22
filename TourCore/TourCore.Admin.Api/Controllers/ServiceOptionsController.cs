using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using TourCore.Application.Abstractions;
using TourCore.Application.Services.ServiceOptions.Commands;
using TourCore.Application.Services.ServiceOptions.Queries;
using TourCore.Contracts.Common;
using TourCore.Contracts.Services.ServiceOptions;

namespace TourCore.Admin.Api.Controllers;

/// <summary>Параметры классов и варианты услуг.</summary>
[ApiController]
[Route("api/v1/services")]
public sealed class ServiceOptionsController : ControllerBase
{
    private readonly IQueryHandler<GetParametersQuery, ServiceParametersDto> _getParametersHandler;
    private readonly ICommandHandler<SaveParametersCommand, ServiceParametersDto> _saveParametersHandler;
    private readonly IQueryHandler<GetServiceVariantsQuery, PagedResponseDto<ServiceVariantDto>> _listVariantsHandler;
    private readonly IQueryHandler<GetServiceVariantQuery, ServiceVariantDto> _getVariantHandler;
    private readonly ICommandHandler<ResolveVariantCommand, ResolveVariantResult> _resolveVariantHandler;
    private readonly ICommandHandler<SaveInsuranceCoverageCommand, VariantResultDto> _saveCoverageHandler;
    private readonly ICommandHandler<SetVariantStateCommand, VariantResultDto> _setStateHandler;

    /// <summary>Подключает обработчики параметров и вариантов.</summary>
    public ServiceOptionsController(
        IQueryHandler<GetParametersQuery, ServiceParametersDto> getParametersHandler,
        ICommandHandler<SaveParametersCommand, ServiceParametersDto> saveParametersHandler,
        IQueryHandler<GetServiceVariantsQuery, PagedResponseDto<ServiceVariantDto>> listVariantsHandler,
        IQueryHandler<GetServiceVariantQuery, ServiceVariantDto> getVariantHandler,
        ICommandHandler<ResolveVariantCommand, ResolveVariantResult> resolveVariantHandler,
        ICommandHandler<SaveInsuranceCoverageCommand, VariantResultDto> saveCoverageHandler,
        ICommandHandler<SetVariantStateCommand, VariantResultDto> setStateHandler)
    {
        _getParametersHandler = getParametersHandler;
        _saveParametersHandler = saveParametersHandler;
        _listVariantsHandler = listVariantsHandler;
        _getVariantHandler = getVariantHandler;
        _resolveVariantHandler = resolveVariantHandler;
        _saveCoverageHandler = saveCoverageHandler;
        _setStateHandler = setStateHandler;
    }

    /// <summary>Получить параметры класса.</summary>
    /// <param name="id">Идентификатор записи.</param>
    /// <returns>Актуальная запись.</returns>
    [HttpGet("service-types/{id:int}/parameters")]
    public async Task<IActionResult> Parameters(
        int id)
    {
        return Ok(await _getParametersHandler.Handle(new GetParametersQuery(id), HttpContext.RequestAborted));
    }

    /// <summary>Сохранить параметры класса.</summary>
    /// <param name="id">Идентификатор записи.</param>
    /// <param name="request">Входные данные операции.</param>
    /// <returns>Актуальная запись.</returns>
    [HttpPut("service-types/{id:int}/parameters")]
    public async Task<IActionResult> SaveParameters(
        int id,
        [FromBody] SaveServiceParametersRequest request)
    {
        return Ok(await _saveParametersHandler.Handle(request.ToCommand(id), HttpContext.RequestAborted));
    }

    /// <summary>Получить страницу вариантов услуги.</summary>
    /// <param name="id">Идентификатор записи.</param>
    /// <param name="request">Фильтры, сортировка и параметры страницы.</param>
    /// <returns>Страница вариантов.</returns>
    [HttpGet("service-items/{id:int}/variants")]
    public async Task<IActionResult> Variants(
        int id,
        [FromQuery] GetServiceVariantsRequest request)
    {
        return Ok(await _listVariantsHandler.Handle(request.ToQuery(id), HttpContext.RequestAborted));
    }

    /// <summary>Получить вариант конкретной услуги.</summary>
    /// <param name="id">Идентификатор записи.</param>
    /// <param name="variantId">Идентификатор варианта.</param>
    /// <returns>Актуальная запись.</returns>
    [HttpGet("service-items/{id:int}/variants/{variantId:int}")]
    public async Task<IActionResult> GetVariant(int id, int variantId)
    {
        return Ok(await _getVariantHandler.Handle(new GetServiceVariantQuery(id, variantId), HttpContext.RequestAborted));
    }

    /// <summary>Найти или создать вариант.</summary>
    /// <param name="id">Идентификатор записи.</param>
    /// <param name="request">Входные данные операции.</param>
    /// <returns>201 для нового варианта, 200 для существующего. Обе операции возвращают вариант и ревизию услуги.</returns>
    [HttpPost("service-items/{id:int}/variants")]
    public async Task<IActionResult> Resolve(
        int id,
        [FromBody] ResolveVariantRequest request)
    {
        var outcome = await _resolveVariantHandler.Handle(request.ToCommand(id), HttpContext.RequestAborted);
        if (!outcome.Created)
            return Ok(outcome.Result);

        return CreatedAtAction(nameof(GetVariant), new
        {
            id,
            variantId = outcome.Result.Variant.Id
        }, outcome.Result);
    }

    /// <summary>Сохранить условия страхования для варианта.</summary>
    /// <param name="id">Идентификатор записи.</param>
    /// <param name="variantId">Идентификатор варианта.</param>
    /// <param name="request">Входные данные операции.</param>
    /// <returns>Вариант с актуальным покрытием и ревизия услуги.</returns>
    [HttpPut("service-items/{id:int}/variants/{variantId:int}/insurance-coverage")]
    public async Task<IActionResult> SaveCoverage(
        int id,
        int variantId,
        [FromBody] SaveInsuranceCoverageRequest request)
    {
        var command = request.ToCommand(id, variantId);
        return Ok(await _saveCoverageHandler.Handle(command, HttpContext.RequestAborted));
    }

    /// <summary>Изменить состояние варианта.</summary>
    /// <param name="id">Идентификатор записи.</param>
    /// <param name="variantId">Идентификатор варианта.</param>
    /// <param name="request">Входные данные операции.</param>
    /// <returns>Вариант и ревизия услуги.</returns>
    [HttpPut("service-items/{id:int}/variants/{variantId:int}")]
    public async Task<IActionResult> SetState(
        int id,
        int variantId,
        [FromBody] VariantStateRequest request)
    {
        return Ok(await _setStateHandler.Handle(request.ToCommand(id, variantId), HttpContext.RequestAborted));
    }
}
