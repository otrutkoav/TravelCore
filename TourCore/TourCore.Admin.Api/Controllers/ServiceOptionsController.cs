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
    private readonly IQueryHandler<GetParametersQuery, ServiceParametersDto> _parameters;
    private readonly ICommandHandler<SaveParametersCommand, ServiceParametersDto> _save;
    private readonly IQueryHandler<GetServiceVariantsQuery, PagedResponseDto<ServiceVariantDto>> _variants;
    private readonly ICommandHandler<ResolveVariantCommand, VariantResultDto> _resolve;
    private readonly ICommandHandler<SaveInsuranceCoverageCommand, VariantResultDto> _coverage;
    private readonly ICommandHandler<SetVariantStateCommand, VariantResultDto> _state;

    /// <summary>Подключает обработчики параметров и вариантов.</summary>
    public ServiceOptionsController(
        IQueryHandler<GetParametersQuery, ServiceParametersDto> parameters,
        ICommandHandler<SaveParametersCommand, ServiceParametersDto> save,
        IQueryHandler<GetServiceVariantsQuery, PagedResponseDto<ServiceVariantDto>> variants,
        ICommandHandler<ResolveVariantCommand, VariantResultDto> resolve,
        ICommandHandler<SaveInsuranceCoverageCommand, VariantResultDto> coverage,
        ICommandHandler<SetVariantStateCommand, VariantResultDto> state)
    {
        _parameters = parameters;
        _save = save;
        _variants = variants;
        _resolve = resolve;
        _coverage = coverage;
        _state = state;
    }

    /// <summary>Получить параметры класса.</summary>
    [HttpGet("service-types/{id:int}/parameters")]
    public async Task<IActionResult> Parameters(
        int id)
    {
        return Ok(await _parameters.Handle(new GetParametersQuery(id), HttpContext.RequestAborted));
    }

    /// <summary>Сохранить параметры класса.</summary>
    [HttpPut("service-types/{id:int}/parameters")]
    public async Task<IActionResult> SaveParameters(
        int id,
        [FromBody] ServiceParametersDto definition)
    {
        return Ok(await _save.Handle(new SaveParametersCommand(id, definition), HttpContext.RequestAborted));
    }

    /// <summary>Получить страницу вариантов услуги.</summary>
    [HttpGet("service-items/{id:int}/variants")]
    public async Task<IActionResult> Variants(
        int id,
        [FromQuery] GetServiceVariantsQuery query)
    {
        query.ServiceItemId = id;
        return Ok(await _variants.Handle(query, HttpContext.RequestAborted));
    }

    /// <summary>Найти или создать вариант.</summary>
    [HttpPost("service-items/{id:int}/variants")]
    public async Task<IActionResult> Resolve(
        int id,
        [FromBody] ResolveVariantRequest request)
    {
        return Ok(await _resolve.Handle(new ResolveVariantCommand(id, request), HttpContext.RequestAborted));
    }

    /// <summary>Сохранить условия страхования для варианта.</summary>
    [HttpPut("service-items/{id:int}/variants/{variantId:int}/insurance-coverage")]
    public async Task<IActionResult> SaveCoverage(
        int id,
        int variantId,
        [FromBody] SaveInsuranceCoverageRequest request)
    {
        var command = new SaveInsuranceCoverageCommand(id, variantId, request);
        return Ok(await _coverage.Handle(command, HttpContext.RequestAborted));
    }

    /// <summary>Изменить состояние варианта.</summary>
    [HttpPut("service-items/{id:int}/variants/{variantId:int}")]
    public async Task<IActionResult> SetState(
        int id,
        int variantId,
        [FromBody] VariantStateRequest request)
    {
        return Ok(await _state.Handle(new SetVariantStateCommand(id, variantId, request), HttpContext.RequestAborted));
    }
}
