using System.Threading;
using System.Threading.Tasks;
using TourCore.Application.Abstractions;
using TourCore.Application.Abstractions.Persistence;
using TourCore.Application.Abstractions.Persistence.Tours;
using TourCore.Application.Abstractions.Services;
using ErrorCode = TourCore.Product.Application.Errors.ProductErrorCode;
using ErrorMessages = TourCore.Product.Application.Errors.ProductErrorMessages;
using TourCore.Application.Common.Exceptions;
using TourCore.Contracts.Tours;
using TourCore.Product.Application.Catalog;
using TourCore.Product.Application.Abstractions.Catalog;
using TourCore.Domain.Tours;

namespace TourCore.Application.Tours
{
    public class ReplaceTourBusTransferHandler
        : ICommandHandler<ReplaceTourBusTransferCommand, TourBusTransferDto>
    {
        private readonly ITourRepository _tours;
        private readonly ITourServiceRepository _services;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IDateTimeProvider _clock;
        private readonly TourBusTransferCommandValidator _validator;
        private readonly IProductCatalogReferences _catalog;

        public ReplaceTourBusTransferHandler(
            ITourRepository tours,
            ITourServiceRepository services,
            IUnitOfWork unitOfWork,
            IDateTimeProvider clock,
            TourBusTransferCommandValidator validator,
            IProductCatalogReferences catalog
        )
        {
            _tours = tours;
            _services = services;
            _unitOfWork = unitOfWork;
            _clock = clock;
            _validator = validator;
            _catalog = catalog;
        }

        public async Task<TourBusTransferDto> Handle(
            ReplaceTourBusTransferCommand command,
            CancellationToken cancellationToken
        )
        {
            _validator.ValidateAndThrow(command);

            var tour = await _tours.GetByIdAsync(command.TourId, cancellationToken);
            if (tour == null)
                throw new NotFoundException(ErrorMessages.TourNotFound, ErrorCode.TourNotFound);
            TourConcurrency.EnsureExpectedRevision(tour, command.ExpectedTourRevision);

            var service = await GetService(
                command.TourId,
                command.TourServiceId,
                cancellationToken
            );
            await ValidateCatalogReferences(command, cancellationToken);
            var transfer = await _services.GetBusTransferAsync(service.Id, cancellationToken);
            var now = _clock.UtcNow;

            if (transfer == null)
            {
                transfer = new TourBusTransfer(
                    service.Id,
                    command.DepartureTimeFrom,
                    command.DepartureTimeTo,
                    command.ArrivalTimeFrom,
                    command.ArrivalTimeTo,
                    now
                );
                await _services.AddBusTransferAsync(transfer, cancellationToken);
            }
            else
            {
                _services.RemoveBusTransferDetails(transfer);
                transfer.UpdateTimeRanges(
                    command.DepartureTimeFrom,
                    command.DepartureTimeTo,
                    command.ArrivalTimeFrom,
                    command.ArrivalTimeTo,
                    now
                );
            }

            transfer.ReplaceDepartureCountries(command.DepartureCountryIds);
            transfer.ReplaceDepartureCities(command.DepartureCityIds);
            transfer.ReplaceArrivalCountries(command.ArrivalCountryIds);
            transfer.ReplaceArrivalCities(command.ArrivalCityIds);
            transfer.ReplaceOptions(command.BusTransferIds);
            transfer.ReplaceBoardingPoints(command.BoardingPointIds);
            transfer.ReplaceTransports(command.TransportIds);
            service.IncrementRevision(now);
            tour.IncrementRevision();
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return transfer.ToDto();
        }

        private async Task ValidateCatalogReferences(
            ReplaceTourBusTransferCommand command,
            CancellationToken cancellationToken)
        {
            var errors = new List<string>();
            if (!await _catalog.CountriesExistAsync(
                    command.DepartureCountryIds.Concat(command.ArrivalCountryIds).Distinct().ToArray(),
                    cancellationToken))
                errors.Add("Одна или несколько выбранных стран не существуют.");
            if (!await _catalog.CitiesBelongToCountriesAsync(
                    command.DepartureCityIds.ToArray(),
                    command.DepartureCountryIds.ToArray(),
                    cancellationToken))
                errors.Add("Города отправления должны принадлежать выбранным странам отправления.");
            if (!await _catalog.CitiesBelongToCountriesAsync(
                    command.ArrivalCityIds.ToArray(),
                    command.ArrivalCountryIds.ToArray(),
                    cancellationToken))
                errors.Add("Города прибытия должны принадлежать выбранным странам прибытия.");
            if (!await _catalog.BusTransfersMatchRouteAsync(
                    command.BusTransferIds.ToArray(),
                    command.DepartureCountryIds.ToArray(),
                    command.DepartureCityIds.ToArray(),
                    command.ArrivalCountryIds.ToArray(),
                    command.ArrivalCityIds.ToArray(),
                    cancellationToken))
                errors.Add("Автобусные переезды должны соответствовать выбранному маршруту.");
            if (!await _catalog.BusTransferPointsBelongToTransfersAsync(
                    command.BoardingPointIds.ToArray(),
                    command.BusTransferIds.ToArray(),
                    cancellationToken))
                errors.Add("Все места посадки должны принадлежать выбранным автобусным переездам.");
            if (!await _catalog.TransportsExistAsync(
                    command.TransportIds.ToArray(),
                    cancellationToken))
                errors.Add("Один или несколько выбранных видов транспорта не существуют.");
            if (errors.Count > 0)
                throw new ValidationException(errors);
        }

        private async Task<TourService> GetService(
            int tourId,
            int serviceId,
            CancellationToken cancellationToken
        )
        {
            var service = await _services.GetByIdAsync(tourId, serviceId, cancellationToken);
            if (service == null)
                throw new NotFoundException(
                    ErrorMessages.TourServiceNotFound,
                    ErrorCode.TourServiceNotFound
                );
            if (service.ServiceTypeId != StandardServiceTypeIds.BusTransfer)
                throw new ValidationException(
                    new[]
                    {
                        "Bus transfer settings are allowed only for the BusTransfer service type.",
                    }
                );
            return service;
        }
    }

    public class GetTourBusTransferHandler
        : IQueryHandler<GetTourBusTransferQuery, TourBusTransferDto>
    {
        private readonly ITourServiceRepository _services;

        public GetTourBusTransferHandler(ITourServiceRepository services)
        {
            _services = services;
        }

        public async Task<TourBusTransferDto> Handle(
            GetTourBusTransferQuery query,
            CancellationToken cancellationToken
        )
        {
            var service = await _services.GetByIdAsync(
                query.TourId,
                query.TourServiceId,
                cancellationToken
            );
            if (service == null)
                throw new NotFoundException(
                    ErrorMessages.TourServiceNotFound,
                    ErrorCode.TourServiceNotFound
                );
            if (service.ServiceTypeId != StandardServiceTypeIds.BusTransfer)
                throw new ValidationException(
                    new[]
                    {
                        "Bus transfer settings are allowed only for the BusTransfer service type.",
                    }
                );

            var transfer = await _services.GetBusTransferAsync(service.Id, cancellationToken);
            return transfer == null ? TourBusTransferMapping.Empty() : transfer.ToDto();
        }
    }
}
