using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using TourCore.Application.Abstractions;
using TourCore.Application.Abstractions.Persistence;
using TourCore.Application.Abstractions.Persistence.Geography;
using TourCore.Application.Common.Errors;
using TourCore.Application.Common.Exceptions;
using TourCore.Application.Geography.GeoPointClasses.Commands;

namespace TourCore.Application.Geography.GeoPointClasses.Handlers;

public sealed class DeleteGeoPointClassHandler : ICommandHandler<DeleteGeoPointClassCommand, bool>
{
    private readonly IGeoPointClassRepository _geoPointClassRepository;
    private readonly IUnitOfWork _unitOfWork;

    public DeleteGeoPointClassHandler(IGeoPointClassRepository geoPointClassRepository, IUnitOfWork unitOfWork)
    {
        _geoPointClassRepository = geoPointClassRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<bool> Handle(DeleteGeoPointClassCommand command, CancellationToken cancellationToken)
    {
        if (command.ExpectedRevision <= 0)
            throw new ValidationException(new Dictionary<string, string[]>
            {
                ["Revision"] = new[] { ErrorCode.GreaterThanZero }
            });

        var entity = await _geoPointClassRepository.GetByIdAsync(command.Id, cancellationToken);
        if (entity == null)
            throw new NotFoundException(ErrorMessages.GeoPointClassNotFound, ErrorCode.GeoPointClassNotFound);

        if (entity.Revision != command.ExpectedRevision)
            throw new ConflictException(ErrorMessages.GeoPointClassRevisionConflict, ErrorCode.GeoPointClassRevisionConflict);

        _geoPointClassRepository.Remove(entity);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return true;
    }
}
