using TourCore.Application.Abstractions;
using TourCore.Application.Abstractions.Persistence;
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

public sealed class SavePartnerGroupHandler :
    ICommandHandler<CreatePartnerGroupCommand, PartnerGroupDto>,
    ICommandHandler<UpdatePartnerGroupCommand, PartnerGroupDto>
{
    private readonly IPartnerGroupRepository _repository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IDateTimeProvider _dateTimeProvider;
    private readonly PartnerCommandValidator _validator;

    public SavePartnerGroupHandler(
        IPartnerGroupRepository repository,
        IUnitOfWork unitOfWork,
        IDateTimeProvider dateTimeProvider,
        PartnerCommandValidator validator)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
        _dateTimeProvider = dateTimeProvider;
        _validator = validator;
    }

    public async Task<PartnerGroupDto> Handle(CreatePartnerGroupCommand command, CancellationToken cancellationToken)
    {
        var disabled = command.IsDisabled ?? false;
        _validator.ValidateGroup(command.Name, command.NameEn, disabled);
        var entity = new PartnerGroup(command.Name, command.NameEn, disabled, _dateTimeProvider.UtcNow);
        await _repository.AddAsync(entity, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return entity.ToDto();
    }

    public async Task<PartnerGroupDto> Handle(UpdatePartnerGroupCommand command, CancellationToken cancellationToken)
    {
        _validator.ValidateGroup(command.Name, command.NameEn, command.IsDisabled, command.Id, command.ExpectedRevision);
        var entity = await _repository.GetByIdAsync(command.Id, cancellationToken);
        if (entity == null)
            throw new NotFoundException(ErrorMessages.PartnerGroupNotFound, ErrorCode.PartnerGroupNotFound);

        if (entity.Revision != command.ExpectedRevision)
            throw new ConflictException(ErrorMessages.PartnerGroupRevisionConflict, ErrorCode.PartnerGroupRevisionConflict);

        entity.Update(command.Name, command.NameEn, command.IsDisabled.Value, _dateTimeProvider.UtcNow);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return entity.ToDto();
    }
}
