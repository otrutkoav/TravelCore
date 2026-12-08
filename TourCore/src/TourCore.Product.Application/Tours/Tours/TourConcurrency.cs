using TourCore.Application.Common.Exceptions;
using TourCore.Domain.Tours;
using ErrorCode = TourCore.Product.Application.Errors.ProductErrorCode;
using ErrorMessages = TourCore.Product.Application.Errors.ProductErrorMessages;

namespace TourCore.Application.Tours;

internal static class TourConcurrency
{
    public static void EnsureExpectedRevision(Tour tour, long expectedRevision)
    {
        if (expectedRevision <= 0)
            throw new ValidationException(new[] { "ExpectedTourRevision must be greater than zero." });
        if (tour.Revision != expectedRevision)
            throw new ConflictException(
                ErrorMessages.TourRevisionConflict,
                ErrorCode.TourRevisionConflict
            );
    }
}
