using TourCore.Application.Abstractions;
using TourCore.Application.Abstractions.Persistence;
using TourCore.Application.Abstractions.Persistence.Geography;
using TourCore.Application.Abstractions.Persistence.Partners;
using TourCore.Application.Abstractions.Services;
using TourCore.Application.Common.Errors;
using TourCore.Application.Common.Exceptions;
using TourCore.Application.Partners.Commands;
using TourCore.Application.Partners.Mappings;
using TourCore.Application.Partners.Validators;
using TourCore.Contracts.Partners;
using TourCore.Domain.Partners.Entities;

namespace TourCore.Application.Partners.Handlers;

public sealed class SavePartnerHandler :
    ICommandHandler<CreatePartnerCommand, PartnerDto>,
    ICommandHandler<UpdatePartnerCommand, PartnerDto>
{
    private readonly IPartnerRepository _repository;
    private readonly IPartnerGroupRepository _groupRepository;
    private readonly ICityRepository _cityRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IDateTimeProvider _dateTimeProvider;
    private readonly PartnerCommandValidator _validator;

    public SavePartnerHandler(
        IPartnerRepository repository,
        IPartnerGroupRepository groupRepository,
        ICityRepository cityRepository,
        IUnitOfWork unitOfWork,
        IDateTimeProvider dateTimeProvider,
        PartnerCommandValidator validator)
    {
        _repository = repository;
        _groupRepository = groupRepository;
        _cityRepository = cityRepository;
        _unitOfWork = unitOfWork;
        _dateTimeProvider = dateTimeProvider;
        _validator = validator;
    }

    public async Task<PartnerDto> Handle(CreatePartnerCommand command, CancellationToken cancellationToken)
    {
        var details = _validator.Validate(command);
        await CheckReferencesAsync(details, null, cancellationToken);
        var entity = new Partner(details, _dateTimeProvider.UtcNow);
        await _repository.AddAsync(entity, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return entity.ToDto();
    }

    public async Task<PartnerDto> Handle(UpdatePartnerCommand command, CancellationToken cancellationToken)
    {
        var details = _validator.Validate(command);
        var entity = await _repository.GetByIdAsync(command.Id, cancellationToken);
        if (entity == null)
            throw new NotFoundException(ErrorMessages.PartnerNotFound, ErrorCode.PartnerNotFound);

        if (entity.Revision != command.ExpectedRevision)
            throw new ConflictException(ErrorMessages.PartnerRevisionConflict, ErrorCode.PartnerRevisionConflict);

        await CheckReferencesAsync(details, entity.GroupId, cancellationToken);
        entity.Update(details, _dateTimeProvider.UtcNow);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return entity.ToDto();
    }

    private async Task CheckReferencesAsync(PartnerDetails details, int? currentGroupId, CancellationToken cancellationToken)
    {
        if (details.CityId.HasValue && !await _cityRepository.ExistsAsync(details.CityId.Value, cancellationToken))
            throw new NotFoundException(ErrorMessages.CityNotFound, ErrorCode.CityNotFound);

        if (!details.GroupId.HasValue || details.GroupId == currentGroupId)
            return;

        var group = await _groupRepository.GetByIdAsync(details.GroupId.Value, cancellationToken);
        if (group == null)
            throw new NotFoundException(ErrorMessages.PartnerGroupNotFound, ErrorCode.PartnerGroupNotFound);

        if (group.IsDisabled)
            throw new ConflictException(ErrorMessages.PartnerGroupDisabled, ErrorCode.PartnerGroupDisabled);
    }
}
