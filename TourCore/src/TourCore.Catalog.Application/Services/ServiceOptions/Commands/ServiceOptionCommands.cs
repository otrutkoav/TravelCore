using TourCore.Contracts.Services.ServiceOptions;

namespace TourCore.Application.Services.ServiceOptions.Commands;

/// <summary>Сохранение полного определения параметров класса.</summary>
/// <param name="ServiceTypeId">Класс услуги.</param>
/// <param name="ExpectedRevision">Прочитанная ревизия класса.</param>
/// <param name="Parameters">Все параметры и значения, включая архивные.</param>
public sealed record SaveParametersCommand(
    int ServiceTypeId, long ExpectedRevision, ServiceParameterDto[] Parameters);

/// <summary>Поиск или создание точного сочетания значений.</summary>
/// <param name="ServiceItemId">Услуга.</param>
/// <param name="ServiceTypeId">Класс услуги.</param>
/// <param name="ExpectedRevision">Прочитанная ревизия услуги.</param>
/// <param name="Values">Выбранные значения.</param>
public sealed record ResolveVariantCommand(
    int ServiceItemId, int ServiceTypeId, long ExpectedRevision, VariantValueDto[] Values);

/// <summary>Изменение состояния варианта.</summary>
/// <param name="ServiceItemId">Услуга.</param>
/// <param name="VariantId">Вариант.</param>
/// <param name="ServiceTypeId">Класс услуги.</param>
/// <param name="ExpectedRevision">Прочитанная ревизия услуги.</param>
/// <param name="IsDisabled">Отправить вариант в архив.</param>
public sealed record SetVariantStateCommand(
    int ServiceItemId, int VariantId, int ServiceTypeId, long ExpectedRevision, bool? IsDisabled);

/// <summary>Сохранение условий страхования.</summary>
/// <param name="ServiceItemId">Услуга.</param>
/// <param name="VariantId">Вариант страховки.</param>
/// <param name="ExpectedRevision">Прочитанная ревизия услуги.</param>
/// <param name="Coverage">Условия страхования.</param>
public sealed record SaveInsuranceCoverageCommand(
    int ServiceItemId, int VariantId, long ExpectedRevision, InsuranceCoverageDto Coverage);
