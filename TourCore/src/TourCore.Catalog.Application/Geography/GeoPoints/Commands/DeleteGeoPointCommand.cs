namespace TourCore.Application.Geography.GeoPoints.Commands;

/// <summary>Удаление геоточки с проверкой ревизии.</summary>
/// <param name="Id">Идентификатор записи.</param>
/// <param name="ExpectedRevision">Ревизия, прочитанная клиентом.</param>
public sealed record DeleteGeoPointCommand(int Id, long ExpectedRevision);
