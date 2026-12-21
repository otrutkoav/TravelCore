using System.Linq.Expressions;
using TourCore.Pricing.Application.Common.Queries;
using TourCore.Pricing.Domain.PriceBlocks;
namespace TourCore.Pricing.Application.PriceBlocks;
public static class PriceBlockSortDefinition
{
    public static readonly SortDefinition<PriceBlock> Instance = new(new SortExpression<PriceBlock>[]
    {
        new("Name", (Expression<Func<PriceBlock,string>>)(x=>x.Name)), new("ServiceTypeId", (Expression<Func<PriceBlock,int>>)(x=>x.ServiceTypeId)),
        new("SeasonId", (Expression<Func<PriceBlock,int>>)(x=>x.SeasonId)), new("SPOTypeId", (Expression<Func<PriceBlock,int>>)(x=>x.SPOTypeId)),
        new("CreatedAt", (Expression<Func<PriceBlock,DateTime>>)(x=>x.CreatedAt)), new("ActivatedAt", (Expression<Func<PriceBlock,DateTime?>>)(x=>x.ActivatedAt)),
        new("State", (Expression<Func<PriceBlock,CostOfferState>>)(x=>x.State)), new("DeactivatedAt", (Expression<Func<PriceBlock,DateTime?>>)(x=>x.DeactivatedAt)),
        new("ActivatedForNetAt", (Expression<Func<PriceBlock,DateTime?>>)(x=>x.ActivatedForNetAt)), new("SaleStartsAt", (Expression<Func<PriceBlock,DateTime?>>)(x=>x.SaleStartsAt)),
        new("SaleEndsAt", (Expression<Func<PriceBlock,DateTime?>>)(x=>x.SaleEndsAt)), new("DaysBeforeCheckInFrom", (Expression<Func<PriceBlock,int?>>)(x=>x.DaysBeforeCheckInFrom)),
        new("PartnerId", (Expression<Func<PriceBlock, int>>)(x => x.PartnerId)),
        new("DaysBeforeCheckInTo", (Expression<Func<PriceBlock,int?>>)(x=>x.DaysBeforeCheckInTo))
    }, (Expression<Func<PriceBlock,DateTime>>)(x=>x.CreatedAt));
}
