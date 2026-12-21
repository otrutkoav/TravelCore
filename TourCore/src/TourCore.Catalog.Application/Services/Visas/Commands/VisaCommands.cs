using TourCore.Contracts.Services.Visas;

namespace TourCore.Application.Services.Visas.Commands;

public sealed record SaveVisaDocumentCommand(int? Id, SaveVisaDocumentRequest Request);

public sealed record SaveVisaDeadlineCommand(int? Id, SaveVisaDeadlineRequest Request);
