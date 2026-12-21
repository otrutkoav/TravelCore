using TourCore.Pricing.Application.Abstractions;
using TourCore.Pricing.Application.Common;
using TourCore.Pricing.Contracts.PriceBlocks;
using TourCore.Pricing.Domain.PriceBlocks;

namespace TourCore.Pricing.Application.PriceBlocks;

public sealed class PriceBlockService
{
    private const int SearchPageSize = 50;
    private readonly IPriceBlockRepository _repository;
    private readonly IPricePackageRepository _pricePackageRepository;
    private readonly ISPOTypeRepository _spoTypeRepository;
    private readonly ICurrentUser _currentUser;
    private readonly IClock _clock;
    private readonly ISupplierCatalog _suppliers;

    public PriceBlockService(
        IPriceBlockRepository repository,
        IPricePackageRepository pricePackageRepository,
        ISPOTypeRepository spoTypeRepository,
        ICurrentUser currentUser,
        IClock clock,
        ISupplierCatalog suppliers)
    {
        _repository = repository;
        _pricePackageRepository = pricePackageRepository;
        _spoTypeRepository = spoTypeRepository;
        _currentUser = currentUser;
        _clock = clock;
        _suppliers = suppliers;
    }

    public async Task<IReadOnlyList<PriceBlockDto>> ListAsync(
        int? pricePackageId,
        CancellationToken cancellationToken)
    {
        var items = await _repository.ListAsync(pricePackageId, cancellationToken);
        return await ToDtosAsync(items, cancellationToken);
    }

    public async Task<PriceBlockDto> GetAsync(int id, CancellationToken cancellationToken)
    {
        var item = await GetRequiredAsync(id, cancellationToken);
        return await DescribeAsync(item, cancellationToken);
    }

    public async Task<PriceBlockPage> SearchAsync(PriceBlockSearch search, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(search);
        if (search.PricePackageId <= 0) throw new ValidationException("Price package is required.");
        if (search.Page <= 0) throw new ValidationException("Page must be greater than zero.");
        if (!PriceBlockSortDefinition.Instance.Contains(search.SortBy)) throw new ValidationException("Unknown price block sort field.");
        if (!Enum.IsDefined(search.SortDirection)) throw new ValidationException("Unknown price block sort direction.");
        var result = await _repository.SearchAsync(search, SearchPageSize, cancellationToken);
        return new PriceBlockPage
        {
            Items = await ToDtosAsync(result.Items, cancellationToken),
            Page = search.Page,
            PageSize = SearchPageSize,
            TotalCount = result.TotalCount
        };
    }

    public async Task<PriceBlockDto> CreateAsync(
        CreatePriceBlockRequest request,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        await ValidateReferencesAsync(request.PricePackageId, request.SPOTypeId, cancellationToken);
        await RequireSupplierAsync(request.PartnerId, cancellationToken);
        var now = _clock.UtcNow;
        var priceBlock = new PriceBlock(
            request.PricePackageId, request.SPOTypeId, request.SeasonId, request.ServiceTypeId,
            request.PartnerId, request.CurrencyId, request.Name, request.Code, request.Description,
            request.Comment, request.OnlineInfoText, request.SaleStartsAt, request.SaleEndsAt,
            request.DaysBeforeCheckInFrom, request.DaysBeforeCheckInTo,
            request.ExcludeFromRecalculation, _currentUser.UserId, now);
        await _repository.AddAsync(priceBlock, cancellationToken);
        await _repository.SaveChangesAsync(cancellationToken);
        return ToDto(priceBlock, true);
    }

    public async Task<PriceBlockDto> UpdateAsync(
        int id,
        UpdatePriceBlockRequest request,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        var priceBlock = await GetRequiredAsync(id, cancellationToken);
        var previousPartner = priceBlock.PartnerId;
        if (previousPartner != request.PartnerId && !priceBlock.CanChangeSupplier())
            throw new SupplierChangeConflictException();

        await ValidateReferencesAsync(request.PricePackageId, request.SPOTypeId, cancellationToken);
        await RequireSupplierAsync(request.PartnerId, cancellationToken);
        priceBlock.Update(
            request.PricePackageId, request.SPOTypeId, request.SeasonId, request.ServiceTypeId,
            request.PartnerId, request.CurrencyId, request.Name, request.Code, request.Description,
            request.Comment, request.OnlineInfoText, request.SaleStartsAt, request.SaleEndsAt,
            request.DaysBeforeCheckInFrom, request.DaysBeforeCheckInTo,
            request.ExcludeFromRecalculation, _clock.UtcNow);
        if (previousPartner == request.PartnerId)
            await _repository.SaveChangesAsync(cancellationToken);
        else
            await _repository.SaveSupplierChangeAsync(priceBlock, previousPartner, cancellationToken);
        return await DescribeAsync(priceBlock, cancellationToken);
    }

    public async Task<PriceBlockDto> CopyAsync(int id, CancellationToken cancellationToken)
    {
        var source = await GetRequiredAsync(id, cancellationToken);
        await RequireSupplierAsync(source.PartnerId, cancellationToken);
        var copy = new PriceBlock(
            source.PricePackageId, source.SPOTypeId, source.SeasonId, source.ServiceTypeId,
            source.PartnerId, source.CurrencyId, CopyName(source.Name), source.Code,
            source.Description, source.Comment, source.OnlineInfoText, source.SaleStartsAt,
            source.SaleEndsAt, source.DaysBeforeCheckInFrom, source.DaysBeforeCheckInTo,
            source.ExcludeFromRecalculation, _currentUser.UserId, _clock.UtcNow);

        await _repository.AddAsync(copy, cancellationToken);
        await _repository.SaveChangesAsync(cancellationToken);
        return ToDto(copy, true);
    }

    public async Task<PriceBlockDto> ChangeStateAsync(
        int id,
        ChangePriceBlockStateRequest request,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        if (!Enum.IsDefined(typeof(CostOfferState), request.State))
            throw new ValidationException("Unknown price block state.");
        var priceBlock = await GetRequiredAsync(id, cancellationToken);
        var state = (CostOfferState)request.State;
        if (state is CostOfferState.Activated or CostOfferState.ActivatedForNetto)
            await RequireSupplierAsync(priceBlock.PartnerId, cancellationToken);
        priceBlock.ChangeState(state, _currentUser.UserId, _clock.UtcNow);
        await _repository.SaveChangesAsync(cancellationToken);
        return await DescribeAsync(priceBlock, cancellationToken);
    }

    public async Task DeleteAsync(int id, CancellationToken cancellationToken)
    {
        var priceBlock = await GetRequiredAsync(id, cancellationToken);
        _repository.Remove(priceBlock);
        await _repository.SaveChangesAsync(cancellationToken);
    }

    private async Task ValidateReferencesAsync(
        int pricePackageId,
        int spoTypeId,
        CancellationToken cancellationToken)
    {
        if (await _pricePackageRepository.GetByIdAsync(pricePackageId, false, cancellationToken) is null)
            throw new ValidationException("Price package does not exist or is deleted.");
        if (await _spoTypeRepository.GetByIdAsync(spoTypeId, cancellationToken) is null)
            throw new ValidationException("SPO type does not exist.");
    }

    private async Task<PriceBlock> GetRequiredAsync(int id, CancellationToken cancellationToken)
    {
        if (id <= 0)
            throw new ValidationException("Price block identifier must be greater than zero.");
        return await _repository.GetByIdAsync(id, cancellationToken)
            ?? throw new NotFoundException($"Price block with identifier '{id}' was not found.", "price_block_not_found");
    }

    private async Task RequireSupplierAsync(int partnerId, CancellationToken cancellationToken)
    {
        var status = partnerId > 0
            ? await _suppliers.GetStatusAsync(partnerId, cancellationToken)
            : SupplierStatus.Missing;
        if (status == SupplierStatus.Active)
            return;

        var message = status switch
        {
            SupplierStatus.Archived => "Поставщик в архиве.",
            SupplierStatus.NotSupplier => "У партнёра нет роли «Поставщик».",
            _ => "Выберите существующего поставщика."
        };
        throw new ValidationException(new Dictionary<string, string[]> { ["PartnerId"] = [message] });
    }

    private async Task<PriceBlockDto[]> ToDtosAsync(IReadOnlyList<PriceBlock> items, CancellationToken cancellationToken)
    {
        var drafts = items.Where(x => x.CanChangeSupplier()).Select(x => x.Id).ToArray();
        var editable = drafts.Length == 0 ? new HashSet<int>() : await _repository.EmptyDraftIdsAsync(drafts, cancellationToken);
        return items.Select(item => ToDto(item, editable.Contains(item.Id))).ToArray();
    }

    private async Task<PriceBlockDto> DescribeAsync(PriceBlock item, CancellationToken cancellationToken)
    {
        var editable = item.CanChangeSupplier()
            && (await _repository.EmptyDraftIdsAsync([item.Id], cancellationToken)).Contains(item.Id);
        return ToDto(item, editable);
    }

    private static PriceBlockDto ToDto(PriceBlock item, bool canChangePartner)
    {
        return new PriceBlockDto
        {
            Id = item.Id, PricePackageId = item.PricePackageId, SPOTypeId = item.SPOTypeId,
            SeasonId = item.SeasonId, ServiceTypeId = item.ServiceTypeId, PartnerId = item.PartnerId,
            CanChangePartner = canChangePartner,
            CurrencyId = item.CurrencyId, Name = item.Name, Code = item.Code,
            Description = item.Description, Comment = item.Comment, OnlineInfoText = item.OnlineInfoText,
            SaleStartsAt = item.SaleStartsAt, SaleEndsAt = item.SaleEndsAt,
            DaysBeforeCheckInFrom = item.DaysBeforeCheckInFrom,
            DaysBeforeCheckInTo = item.DaysBeforeCheckInTo,
            ExcludeFromRecalculation = item.ExcludeFromRecalculation, State = (byte)item.State,
            CreatedAt = item.CreatedAt, UpdatedAt = item.UpdatedAt,
            SentForReviewAt = item.SentForReviewAt, ActivatedForNetAt = item.ActivatedForNetAt,
            ActivatedAt = item.ActivatedAt, DeactivatedAt = item.DeactivatedAt,
            CreatedByUserId = item.CreatedByUserId,
            SentForReviewByUserId = item.SentForReviewByUserId,
            ActivatedForNetByUserId = item.ActivatedForNetByUserId,
            ActivatedByUserId = item.ActivatedByUserId,
            DeactivatedByUserId = item.DeactivatedByUserId
        };
    }

    private static string CopyName(string sourceName)
    {
        const string suffix = " (копия)";
        var availableLength = PriceBlock.MaximumNameLength - suffix.Length;
        return sourceName[..Math.Min(sourceName.Length, availableLength)] + suffix;
    }
}
