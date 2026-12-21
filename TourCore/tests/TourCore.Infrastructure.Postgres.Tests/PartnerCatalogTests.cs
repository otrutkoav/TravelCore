using Microsoft.EntityFrameworkCore;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using TourCore.Application.Abstractions.Services;
using TourCore.Application.Common.Errors;
using TourCore.Application.Common.Exceptions;
using TourCore.Application.Common.Queries;
using TourCore.Application.Partners.Commands;
using TourCore.Application.Partners.Handlers;
using TourCore.Application.Partners.Queries;
using TourCore.Application.Partners.Validators;
using TourCore.Domain.Geography.Entities;
using TourCore.Infrastructure.Postgres.Common;
using TourCore.Infrastructure.Postgres.Persistence;
using TourCore.Infrastructure.Postgres.Persistence.Repositories;

namespace TourCore.Infrastructure.Postgres.Tests;

[TestClass]
[TestCategory("PostgreSQL")]
public sealed class PartnerCatalogTests : PostgresIntegrationTestBase
{
    private sealed class Clock : IDateTimeProvider
    {
        public DateTime UtcNow => DateTime.UtcNow;
    }

    private SavePartnerHandler Writer => new(
        new PartnerRepository(DbContext),
        new PartnerGroupRepository(DbContext),
        new CityRepository(DbContext),
        new UnitOfWork(DbContext, new ConcurrencyConflictRegistry()),
        new Clock(),
        new PartnerCommandValidator());

    private GetPartnersHandler Reader => new(
        new PartnerRepository(DbContext),
        new PagedQueryExecutor(new EfCoreQuerySpecificationExecutor(DbContext)));

    [TestMethod]
    public async Task Partner_assignment_archive_and_role_removal_preserve_identity()
    {
        var token = CancellationToken.None;
        var groups = new SavePartnerGroupHandler(
            new PartnerGroupRepository(DbContext),
            new UnitOfWork(DbContext, new ConcurrencyConflictRegistry()),
            new Clock(),
            new PartnerCommandValidator());
        var group = await groups.Handle(new CreatePartnerGroupCommand { Name = "Local" }, token);
        var partner = await Writer.Handle(new CreatePartnerCommand
        {
            Name = " First ",
            GroupId = group.Id,
            RoleCodes = ["Agent", "Supplier"]
        }, token);
        Assert.IsTrue(partner.Id > 1);
        Assert.AreEqual("First", partner.Name);
        await groups.Handle(new UpdatePartnerGroupCommand
        {
            Id = group.Id,
            ExpectedRevision = group.Revision,
            Name = group.Name,
            IsDisabled = true
        }, token);
        DbContext.ChangeTracker.Clear();
        var error = await Assert.ThrowsExactlyAsync<ConflictException>(() =>
            Writer.Handle(new CreatePartnerCommand { Name = "Second", GroupId = group.Id }, token));
        Assert.AreEqual(ErrorCode.PartnerGroupDisabled, error.Code);

        var update = new UpdatePartnerCommand
        {
            Id = partner.Id,
            Name = partner.Name,
            ExpectedRevision = partner.Revision,
            GroupId = group.Id,
            IsDisabled = true,
            RoleCodes = ["Agent"]
        };
        var archived = await Writer.Handle(update, token);
        Assert.AreEqual(2L, archived.Revision);
        await Assert.ThrowsExactlyAsync<ConflictException>(() => Writer.Handle(update, token));
        DbContext.ChangeTracker.Clear();
        var saved = await Reader.Handle(new GetPartnerByIdQuery(partner.Id), token);
        Assert.IsTrue(saved.IsDisabled);
        CollectionAssert.AreEqual(new[] { "Agent" }, saved.RoleCodes);
        update.ExpectedRevision = saved.Revision;
        update.IsDisabled = false;
        update.RoleCodes = [];
        var restored = await Writer.Handle(update, token);
        Assert.AreEqual(partner.Id, restored.Id);
        Assert.AreEqual(0, await DbContext.PartnerRoles.CountAsync(x => x.PartnerId == partner.Id));
    }

    [TestMethod]
    public async Task Filters_and_paging_do_not_duplicate_partners_with_two_roles()
    {
        var token = CancellationToken.None;
        var command = new CreatePartnerCommand
        {
            Name = "Same",
            FullName = "Travel Company",
            RoleCodes = ["Supplier", "Agent"]
        };
        await Writer.Handle(command, token);
        var second = await Writer.Handle(command, token);
        command.IsDisabled = true;
        await Writer.Handle(command, token);
        await Writer.Handle(new CreatePartnerCommand { Name = "Travel" }, token);

        var query = new GetPartnersQuery
        {
            Page = 2,
            PageSize = 1,
            SortBy = "name",
            Filter = { IsDisabled = false, RoleCode = "Supplier", Search = "travel" }
        };
        var page = await Reader.Handle(query, token);
        Assert.AreEqual(2, page.TotalCount);
        Assert.AreEqual(second.Id, page.Items.Single().Id);
        CollectionAssert.AreEqual(new[] { "Agent", "Supplier" }, page.Items.Single().RoleCodes);
        var lookup = new GetPartnersQuery { Filter = { Ids = [second.Id, second.Id] } };
        var selection = await Reader.Handle(lookup, token);
        Assert.AreEqual(second.Id, selection.Items.Single().Id);
        lookup.Filter.Ids = Enumerable.Range(1, 101).ToArray();
        await Assert.ThrowsExactlyAsync<ValidationException>(() => Reader.Handle(lookup, token));
    }

    [TestMethod]
    public async Task Directory_uses_exact_name_country_city_and_group_on_the_server()
    {
        var token = CancellationToken.None;
        var country = new Country("XPP", "XPP", "XPP", "XP", "XPP", 1, DateTime.UtcNow);
        DbContext.Countries.Add(country);
        await DbContext.SaveChangesAsync();
        var city = new City(country.Id, "City", "City", "XPC", 1, false, DateTime.UtcNow);
        DbContext.Cities.Add(city);
        var group = new Domain.Partners.Entities.PartnerGroup("Local", null, false, DateTime.UtcNow);
        DbContext.PartnerGroups.Add(group);
        await DbContext.SaveChangesAsync();
        var command = new CreatePartnerCommand { Name = "Local", CityId = city.Id, GroupId = group.Id };
        var partner = await Writer.Handle(command, token);
        command.Name = "Local Two";
        await Writer.Handle(command, token);
        command.Name = "Local";
        command.GroupId = null;
        await Writer.Handle(command, token);
        DbContext.ChangeTracker.Clear();

        var query = new GetPartnersQuery
        {
            SortBy = "cityId",
            Filter = { CityId = city.Id, CountryId = country.Id, GroupId = group.Id, ExactName = " local " }
        };
        var result = await Reader.Handle(query, token);
        var item = result.Items.Single();
        Assert.AreEqual(partner.Id, item.Id);
        Assert.AreEqual(city.Name, item.CityName);
        Assert.AreEqual(group.Name, item.GroupName);
        query.Filter.CountryId = country.Id + 1;
        Assert.AreEqual(0, (await Reader.Handle(query, token)).TotalCount);
    }

    [TestMethod]
    public async Task Archive_reserves_normalized_code()
    {
        var token = CancellationToken.None;
        var saved = await Writer.Handle(new CreatePartnerCommand
        {
            Name = "First",
            Code = " mix ",
            IsDisabled = true
        }, token);
        Assert.AreEqual("MIX", saved.Code);
        var error = await Assert.ThrowsExactlyAsync<ConflictException>(() =>
            Writer.Handle(new CreatePartnerCommand { Name = "Other", Code = "MiX" }, token));
        Assert.AreEqual(ErrorCode.PartnerCodeExists, error.Code);
    }
}
