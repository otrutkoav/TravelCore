using Microsoft.VisualStudio.TestTools.UnitTesting;
using TourCore.Application.Common.Queries;

namespace TourCore.Infrastructure.Postgres.Tests;

internal static class CatalogPageAssertions
{
    internal static async Task AssertTwoRowsAsync(
        PagedQuery query, Func<Task<int>> readId, int firstId, int secondId, string defaultSort)
    {
        var original = (query.Page, query.PageSize, query.SortBy, query.SortDirection);
        try
        {
            query.PageSize = 1;
            query.Page = 1;
            query.SortBy = "id";
            query.SortDirection = SortDirection.Asc;
            Assert.AreEqual(firstId, await readId());
            query.SortDirection = SortDirection.Desc;
            Assert.AreEqual(secondId, await readId());
            query.Page = 2;
            Assert.AreEqual(firstId, await readId());

            // Both rows are active. Tie-breaking must remain ascending even for a descending sort.
            query.SortBy = "isDisabled";
            Assert.AreEqual(secondId, await readId());
            query.Page = 1;
            Assert.AreEqual(firstId, await readId());
            query.SortBy = defaultSort;
            var expected = await readId();
            query.SortBy = "unknown_field";
            Assert.AreEqual(expected, await readId());
        }
        finally
        {
            (query.Page, query.PageSize, query.SortBy, query.SortDirection) = original;
        }
    }
}
