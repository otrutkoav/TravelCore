using TourCore.Contracts.Services.ServiceOptions;

namespace TourCore.Application.Services.ServiceOptions.Commands;

/// <summary>Результат разрешения варианта.</summary>
/// <param name="Result">Сохранённая запись и ревизия услуги.</param>
/// <param name="Created">Создана новая запись.</param>
public sealed record ResolveVariantResult(VariantResultDto Result, bool Created);
