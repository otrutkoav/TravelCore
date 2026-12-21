using TourCore.Contracts.Services.ServiceOptions;

namespace TourCore.Application.Services.ServiceOptions.Commands;

/// <summary>Сохранение полного определения параметров с проверкой ревизии класса.</summary>
public sealed record SaveParametersCommand(int ServiceTypeId, ServiceParametersDto Definition);

/// <summary>Найти либо создать комбинацию для указанной услуги.</summary>
public sealed record ResolveVariantCommand(int ServiceItemId, ResolveVariantRequest Request);

/// <summary>Архивирование или восстановление варианта.</summary>
public sealed record SetVariantStateCommand(int ServiceItemId, int VariantId, VariantStateRequest Request);

/// <summary>Сохранить профиль страхования варианта.</summary>
public sealed record SaveInsuranceCoverageCommand(int ServiceItemId, int VariantId, SaveInsuranceCoverageRequest Request);
