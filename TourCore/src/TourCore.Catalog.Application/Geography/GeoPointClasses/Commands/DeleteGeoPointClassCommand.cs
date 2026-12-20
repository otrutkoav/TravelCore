namespace TourCore.Application.Geography.GeoPointClasses.Commands;

/// <summary>Удаление класса геоточек с проверкой ревизии.</summary>
/// <param name="Id">Идентификатор записи.</param>
/// <param name="ExpectedRevision">Ревизия, прочитанная клиентом.</param>
public sealed record DeleteGeoPointClassCommand(int Id, long ExpectedRevision);
