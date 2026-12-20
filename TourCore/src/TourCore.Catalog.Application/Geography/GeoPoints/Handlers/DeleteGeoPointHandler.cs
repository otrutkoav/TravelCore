using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using TourCore.Application.Abstractions;
using TourCore.Application.Abstractions.Persistence;
using TourCore.Application.Abstractions.Persistence.Geography;
using TourCore.Application.Common.Errors;
using TourCore.Application.Common.Exceptions;
using TourCore.Application.Geography.GeoPoints.Commands;

namespace TourCore.Application.Geography.GeoPoints.Handlers;

public sealed class DeleteGeoPointHandler : ICommandHandler<DeleteGeoPointCommand, bool>
{
    private readonly IGeoPointRepository _geoPointRepository;
    private readonly IUnitOfWork _unitOfWork;

    public DeleteGeoPointHandler(IGeoPointRepository geoPointRepository, IUnitOfWork unitOfWork)
    {
        _geoPointRepository = geoPointRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<bool> Handle(DeleteGeoPointCommand command, CancellationToken cancellationToken)
    {
        if (command.ExpectedRevision <= 0)
            throw new ValidationException(new Dictionary<string, string[]>
            {
                ["Revision"] = new[] { ErrorCode.GreaterThanZero }
            });

        var entity = await _geoPointRepository.GetByIdAsync(command.Id, cancellationToken);
        if (entity == null)
            throw new NotFoundException(ErrorMessages.GeoPointNotFound, ErrorCode.GeoPointNotFound);

        if (entity.Revision != command.ExpectedRevision)
            throw new ConflictException(ErrorMessages.GeoPointRevisionConflict, ErrorCode.GeoPointRevisionConflict);

        _geoPointRepository.Remove(entity);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return true;
    }
}
