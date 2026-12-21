using Microsoft.EntityFrameworkCore;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using TourCore.Application.Abstractions.Services;
using TourCore.Application.Common.Exceptions;
using TourCore.Application.Common.Queries;
using TourCore.Application.Services.ServiceItems.Commands;
using TourCore.Application.Services.ServiceItems.Handlers;
using TourCore.Application.Services.ServiceItems.Validators;
using TourCore.Application.Services.ServiceOptions.Commands;
using TourCore.Application.Services.ServiceOptions.Handlers;
using TourCore.Application.Services.ServiceOptions.Queries;
using TourCore.Application.Services.ServiceOptions.Validators;
using TourCore.Domain.Finance.Entities;
using TourCore.Domain.Services.Enums;
using TourCore.Infrastructure.Postgres.Persistence.Repositories.Finance;
using TourCore.Contracts.Services.ServiceOptions;
using TourCore.Infrastructure.Postgres.Common;
using TourCore.Infrastructure.Postgres.Persistence;
using TourCore.Infrastructure.Postgres.Persistence.Repositories;

using TourCore.Domain.Services.Entities;
using TourCore.Infrastructure.Postgres.Persistence.Repositories.Services;

namespace TourCore.Infrastructure.Postgres.Tests;

[TestClass]
[TestCategory("PostgreSQL")]
public sealed class ServiceOptionTests : PostgresIntegrationTestBase
{
    private sealed class Clock : IDateTimeProvider
    {
        public DateTime UtcNow => DateTime.UtcNow;
    }

    private SaveServiceItemHandler Writer => new(
        new ServiceItemRepository(DbContext),
        new UnitOfWork(DbContext, new ConcurrencyConflictRegistry()),
        new Clock(),
        new ServiceOptionsRepository(DbContext),
        new CityRepository(DbContext),
        new CountryRepository(DbContext),
        new ServiceItemCommandValidator());

    [TestMethod]
    public async Task Insurance_coverage_belongs_to_one_variant_and_obeys_service_revision_and_archive()
    {
        var token = CancellationToken.None;
        var type = await DbContext.ServiceTypes.SingleAsync(x => x.Id == (int)ServiceTypeEnum.Insurance);
        Assert.AreEqual(ServiceStorageKind.ServiceItems, type.StorageKind);
        Assert.AreEqual(RoutePointMode.None, type.RoutePointMode);
        var rate = new Rate("XIC", "Insurance currency", DateTime.UtcNow);
        DbContext.Add(rate);
        await DbContext.SaveChangesAsync();
        var create = new CreateServiceItemCommand { ServiceTypeId = type.Id, Name = "Medical" };
        var item = await Writer.Handle(create, token);
        create.Name = "Travel";
        var other = await Writer.Handle(create, token);
        var variant = await DbContext.ServiceVariants.SingleAsync(x => x.ServiceItemId == item.Id);
        DbContext.ChangeTracker.Clear();
        var repository = new ServiceOptionsRepository(DbContext);
        var unit = new UnitOfWork(DbContext, new ConcurrencyConflictRegistry());
        var writer = new SaveInsuranceCoverageHandler(repository, new RateRepository(DbContext), unit,
            new Clock(), new InsuranceCoverageValidator());
        var variants = new ServiceVariantsHandler(repository, unit, new Clock(),
            new PagedQueryExecutor(new EfCoreQuerySpecificationExecutor(DbContext)));
        var request = new SaveInsuranceCoverageRequest
        {
            Revision = item.Revision,
            Coverage = new InsuranceCoverageDto
            {
                Program = " Basic ", Territory = "Europe", Risks = [" Sport ", "Medical"],
                RateId = rate.Id, InsuredAmount = 50000, Deductible = 25.75m
            }
        };
        var command = new SaveInsuranceCoverageCommand(item.Id, variant.Id, request);
        await Assert.ThrowsExactlyAsync<NotFoundException>(() =>
            writer.Handle(command with { ServiceItemId = other.Id }, token));
        var saved = await writer.Handle(command, token);
        Assert.AreEqual(item.Revision + 1, saved.Revision);
        DbContext.ChangeTracker.Clear();
        var query = new GetServiceVariantsQuery { ServiceItemId = item.Id, Page = 1, PageSize = 20 };
        var profile = (await variants.Handle(query, token)).Items.Single().Coverage;
        Assert.AreEqual("Basic", profile.Program);
        Assert.AreEqual("Sport", profile.Risks.First());
        Assert.AreEqual(25.75m, profile.Deductible);
        Assert.AreEqual(rate.Id, profile.RateId);
        await Assert.ThrowsExactlyAsync<ConflictException>(() => writer.Handle(command, token));
        request.Revision = saved.Revision;
        request.Coverage.Program = "Plus";
        request.Coverage.RateId = int.MaxValue;
        await Assert.ThrowsExactlyAsync<NotFoundException>(() => writer.Handle(command, token));
        request.Coverage.RateId = rate.Id;
        var updated = await writer.Handle(command, token);
        DbContext.ChangeTracker.Clear();
        var state = new VariantStateRequest { ServiceTypeId = type.Id, Revision = updated.Revision, IsDisabled = true };
        var archived = await variants.Handle(new SetVariantStateCommand(item.Id, variant.Id, state), token);
        Assert.AreEqual("Plus", archived.Variant.Coverage.Program);
        request.Revision = archived.Revision;
        DbContext.ChangeTracker.Clear();
        await Assert.ThrowsExactlyAsync<ConflictException>(() => writer.Handle(command, token));
    }

    [TestMethod]
    public async Task Variant_identity_is_stable_and_active_choices_protect_the_definition()
    {
        var token = CancellationToken.None;
        var type = new ServiceType("Trip", DateTime.UtcNow);
        DbContext.Add(type);
        await DbContext.SaveChangesAsync();
        var repository = new ServiceOptionsRepository(DbContext);
        var unit = new UnitOfWork(DbContext, new ConcurrencyConflictRegistry());
        var parameters = new ServiceParametersHandler(repository, unit, new Clock());
        var variants = new ServiceVariantsHandler(repository, unit, new Clock(),
            new PagedQueryExecutor(new EfCoreQuerySpecificationExecutor(DbContext)));
        var definition = new ServiceParametersDto
        {
            Revision = type.Revision,
            Parameters =
            [
                new ServiceParameterDto
                {
                    Code = "lang", Name = "Язык", IsRequired = true,
                    Values = [new ParameterValueDto { Code = "EN", Name = "Английский" }]
                },
                new ServiceParameterDto
                {
                    Code = "meal", Name = "Питание", SortOrder = 1,
                    Values = [new ParameterValueDto { Code = "BB", Name = "Завтрак" }]
                }
            ]
        };
        var saved = await parameters.Handle(new SaveParametersCommand(type.Id, definition), token);
        DbContext.ChangeTracker.Clear();
        var item = await Writer.Handle(new CreateServiceItemCommand { ServiceTypeId = type.Id, Name = "Test" }, token);
        var page = new GetServiceVariantsQuery { ServiceItemId = item.Id, Page = 1, PageSize = 20 };
        Assert.AreEqual(0, (await variants.Handle(page, token)).TotalCount);
        var language = saved.Parameters.Single(p => p.Code == "LANG");
        var meal = saved.Parameters.Single(p => p.Code == "MEAL");
        language.Code = "NEW";
        await Assert.ThrowsExactlyAsync<ValidationException>(() =>
            parameters.Handle(new SaveParametersCommand(type.Id, saved), token));
        language.Code = "LANG";
        var first = new VariantValueDto(language.Id, language.Values.Single().Id);
        var second = new VariantValueDto(meal.Id, meal.Values.Single().Id);
        var request = new ResolveVariantRequest { ServiceTypeId = type.Id, Revision = item.Revision, Values = [second] };
        var resolve = new ResolveVariantCommand(item.Id, request);
        await Assert.ThrowsExactlyAsync<ValidationException>(() => variants.Handle(resolve, token));
        request.Values = [new VariantValueDto(language.Id, second.ValueId)];
        await Assert.ThrowsExactlyAsync<ValidationException>(() => variants.Handle(resolve, token));
        request.Values = [second, first];
        var created = await variants.Handle(resolve, token);
        DbContext.ChangeTracker.Clear();
        request.Values = [first, second];
        Assert.AreEqual(created.Variant.Id, (await variants.Handle(resolve, token)).Variant.Id);
        request.Values = [first];
        await Assert.ThrowsExactlyAsync<ConflictException>(() => variants.Handle(resolve, token));
        page.Filter.ValueId = second.ValueId;
        Assert.AreEqual(2, (await variants.Handle(page, token)).Items.Single().Values.Length);

        meal.Values.Single().IsDisabled = true;
        var edit = new SaveParametersCommand(type.Id, saved);
        await Assert.ThrowsExactlyAsync<ConflictException>(() => parameters.Handle(edit, token));
        var state = new VariantStateRequest { ServiceTypeId = type.Id, Revision = created.Revision, IsDisabled = true };
        var toggle = new SetVariantStateCommand(item.Id, created.Variant.Id, state);
        var archived = await variants.Handle(toggle, token);
        DbContext.ChangeTracker.Clear();
        await parameters.Handle(edit, token);
        DbContext.ChangeTracker.Clear();
        state.Revision = archived.Revision;
        state.IsDisabled = false;
        await Assert.ThrowsExactlyAsync<ValidationException>(() => variants.Handle(toggle, token));
    }
}
