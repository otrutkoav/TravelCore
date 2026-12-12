using System.Text.Json;
using System.Xml.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace TravelCore.Architecture.Tests;

[TestClass]
public sealed class WorkspaceArchitectureTests
{
    private static readonly string WorkspaceRoot = FindWorkspaceRoot();

    [TestMethod]
    public void Service_defaults_is_referenced_only_by_api_projects()
    {
        var violations = ProductionProjects()
            .Where(project => ProjectReferences(project)
                .Any(reference => reference == "TourCore.ServiceDefaults"))
            .Where(project => !ProjectName(project).EndsWith(".Api", StringComparison.Ordinal))
            .Select(Relative)
            .ToArray();

        CollectionAssert.AreEqual(Array.Empty<string>(), violations);
    }

    [TestMethod]
    public void Layer_dependencies_follow_workspace_rules()
    {
        var violations = new List<string>();
        foreach (var project in ProductionProjects())
        {
            var name = ProjectName(project);
            foreach (var reference in ProjectReferences(project))
            {
                if (IsForbiddenReference(name, reference))
                    violations.Add($"{Relative(project)} -> {reference}");
            }
        }

        CollectionAssert.AreEqual(Array.Empty<string>(), violations.ToArray());
    }

    [TestMethod]
    public void Deployable_apis_expose_health_and_development_only_swagger()
    {
        var hosts = new[]
        {
            Path.Combine(WorkspaceRoot, "TourCore", "TourCore.Admin.Api"),
            Path.Combine(WorkspaceRoot, "TourCoreIdentity", "src", "TourCore.Identity.Api"),
            Path.Combine(WorkspaceRoot, "TourCoreSearch", "src", "TourCore.Search.Api")
        };

        var violations = new List<string>();
        foreach (var host in hosts)
        {
            var source = string.Join('\n', SourceFiles(host).Select(File.ReadAllText));
            if (!source.Contains("/health/live", StringComparison.Ordinal))
                violations.Add($"{Relative(host)}: missing /health/live");
            if (!source.Contains("/health/ready", StringComparison.Ordinal))
                violations.Add($"{Relative(host)}: missing /health/ready");
            if (!source.Contains("IsDevelopment()", StringComparison.Ordinal) ||
                !source.Contains("UseSwagger()", StringComparison.Ordinal))
                violations.Add($"{Relative(host)}: Swagger is not development-gated");
        }

        CollectionAssert.AreEqual(Array.Empty<string>(), violations.ToArray());
    }

    [TestMethod]
    public void Production_configuration_does_not_contain_secrets_or_tls_bypass()
    {
        var violations = new List<string>();
        foreach (var path in ProductionAppSettings())
        {
            using var document = JsonDocument.Parse(File.ReadAllText(path));
            InspectConfiguration(document.RootElement, string.Empty, Relative(path), violations);
        }

        CollectionAssert.AreEqual(Array.Empty<string>(), violations.ToArray());
    }

    [TestMethod]
    public void Controllers_do_not_import_domain_entities()
    {
        var violations = ControllerFiles()
            .Where(path => File.ReadAllLines(path).Any(line =>
                line.StartsWith("using ", StringComparison.Ordinal) &&
                line.Contains(".Domain", StringComparison.Ordinal)))
            .Select(Relative)
            .ToArray();

        CollectionAssert.AreEqual(Array.Empty<string>(), violations);
    }

    [TestMethod]
    public void Admin_controllers_propagate_request_cancellation()
    {
        var controllerDirectory = Path.Combine(
            WorkspaceRoot,
            "TourCore",
            "TourCore.Admin.Api",
            "Controllers");
        var violations = SourceFiles(controllerDirectory)
            .Where(path => File.ReadAllText(path).Contains(
                "CancellationToken.None",
                StringComparison.Ordinal))
            .Select(Relative)
            .ToArray();

        CollectionAssert.AreEqual(Array.Empty<string>(), violations);
    }

    [TestMethod]
    public void Unit_of_work_delegates_concurrency_conflict_mapping()
    {
        var path = Path.Combine(
            WorkspaceRoot,
            "TourCore",
            "TourCore.Infrastructure.Postgres",
            "Persistence",
            "UnitOfWork.cs");
        var source = File.ReadAllText(path);

        Assert.IsTrue(source.Contains("IConcurrencyConflictRegistry", StringComparison.Ordinal));
        Assert.IsFalse(source.Contains("entry.Entity is", StringComparison.Ordinal));
        Assert.IsFalse(source.Contains("typeof(", StringComparison.Ordinal));
    }

    [TestMethod]
    public void Dangerous_certificate_validator_remains_development_guarded()
    {
        var path = Path.Combine(
            WorkspaceRoot,
            "TourCoreSearch",
            "src",
            "TourCore.Search.Infrastructure.Http",
            "DependencyInjection.cs");
        var source = File.ReadAllText(path);

        Assert.IsTrue(source.Contains(
            "DangerousAcceptAnyServerCertificateValidator",
            StringComparison.Ordinal));
        Assert.IsTrue(source.Contains(
            "environment.IsDevelopment()",
            StringComparison.Ordinal));
        Assert.IsTrue(source.Contains(
            "!options.AllowUntrustedDevelopmentCertificates",
            StringComparison.Ordinal));
    }

    [TestMethod]
    public void Public_search_endpoints_are_rate_limited()
    {
        var apiRoot = Path.Combine(
            WorkspaceRoot,
            "TourCoreSearch",
            "src",
            "TourCore.Search.Api");
        var source = string.Join('\n', SourceFiles(apiRoot).Select(File.ReadAllText));

        Assert.IsTrue(source.Contains("AddRateLimiter", StringComparison.Ordinal));
        Assert.IsTrue(source.Contains("UseRateLimiter", StringComparison.Ordinal));
        Assert.IsTrue(source.Contains(
            "EnableRateLimiting(SearchRateLimitPolicies.Search)",
            StringComparison.Ordinal));
        Assert.IsTrue(source.Contains(
            "EnableRateLimiting(SearchRateLimitPolicies.Filters)",
            StringComparison.Ordinal));
    }

    [TestMethod]
    public void Deployable_apis_use_common_model_validation_pipeline()
    {
        var programs = new[]
        {
            Path.Combine(WorkspaceRoot, "TourCore", "TourCore.Admin.Api", "Program.cs"),
            Path.Combine(WorkspaceRoot, "TourCoreIdentity", "src", "TourCore.Identity.Api", "Program.cs"),
            Path.Combine(WorkspaceRoot, "TourCoreSearch", "src", "TourCore.Search.Api", "Program.cs")
        };
        var violations = programs
            .Where(path => !File.ReadAllText(path).Contains(
                "AddTravelCoreModelValidation",
                StringComparison.Ordinal))
            .Select(Relative)
            .ToArray();

        CollectionAssert.AreEqual(Array.Empty<string>(), violations);
    }

    [TestMethod]
    public void Tour_http_inputs_are_contract_types()
    {
        var controllerDirectory = Path.Combine(
            WorkspaceRoot,
            "TourCore",
            "TourCore.Admin.Api",
            "Controllers");
        var source = string.Join(
            '\n',
            Directory.EnumerateFiles(controllerDirectory, "Tour*.cs", SearchOption.TopDirectoryOnly)
                .Select(File.ReadAllText));

        Assert.IsFalse(source.Contains("[FromBody] CreateTourCommand", StringComparison.Ordinal));
        Assert.IsFalse(source.Contains("[FromBody] UpdateTourCommand", StringComparison.Ordinal));
        Assert.IsFalse(source.Contains("[FromBody] CreateTourTypeCommand", StringComparison.Ordinal));
        Assert.IsFalse(source.Contains("[FromBody] UpdateTourTypeCommand", StringComparison.Ordinal));
        Assert.IsFalse(source.Contains("[FromBody] CreateTourServiceCommand", StringComparison.Ordinal));
        Assert.IsFalse(source.Contains("[FromBody] UpdateTourServiceCommand", StringComparison.Ordinal));
        Assert.IsFalse(source.Contains("[FromBody] ReorderTourServicesCommand", StringComparison.Ordinal));
        Assert.IsFalse(source.Contains("[FromBody] ReplaceTourFlightsCommand", StringComparison.Ordinal));
        Assert.IsFalse(source.Contains("[FromBody] ReplaceTourHotelsCommand", StringComparison.Ordinal));
        Assert.IsFalse(source.Contains("[FromBody] ReplaceTourBusTransferCommand", StringComparison.Ordinal));
        Assert.IsFalse(source.Contains("[FromBody] ReplaceTourRailwayTransferCommand", StringComparison.Ordinal));
        Assert.IsFalse(source.Contains("[FromQuery] GetToursQuery", StringComparison.Ordinal));
        Assert.IsFalse(source.Contains("[FromQuery] GetTourTypesQuery", StringComparison.Ordinal));
        Assert.IsTrue(source.Contains("[FromBody] CreateTourRequest", StringComparison.Ordinal));
        Assert.IsTrue(source.Contains("[FromBody] UpdateTourRequest", StringComparison.Ordinal));
    }

    [TestMethod]
    public void Hotel_http_inputs_are_contract_types()
    {
        var path = Path.Combine(
            WorkspaceRoot,
            "TourCore",
            "TourCore.Admin.Api",
            "Controllers",
            "HotelsController.cs");
        var source = File.ReadAllText(path);

        Assert.IsFalse(source.Contains("[FromBody] CreateHotelCommand", StringComparison.Ordinal));
        Assert.IsFalse(source.Contains("[FromBody] UpdateHotelCommand", StringComparison.Ordinal));
        Assert.IsTrue(source.Contains("[FromBody] CreateHotelRequest", StringComparison.Ordinal));
        Assert.IsTrue(source.Contains("[FromBody] UpdateHotelRequest", StringComparison.Ordinal));

        var catalogControllers = new[]
        {
            "HotelCategoriesController.cs", "RoomCategoriesController.cs",
            "RoomTypesController.cs", "MealTypesController.cs",
            "AccommodationTypesController.cs", "AccommodationPlacementRulesController.cs"
        };
        var catalogSource = string.Join(
            '\n',
            catalogControllers.Select(name => File.ReadAllText(Path.Combine(
                WorkspaceRoot, "TourCore", "TourCore.Admin.Api", "Controllers", name))));

        Assert.IsFalse(catalogSource.Contains("[FromBody] CreateHotelCategoryCommand", StringComparison.Ordinal));
        Assert.IsFalse(catalogSource.Contains("[FromBody] UpdateRoomTypeCommand", StringComparison.Ordinal));
        Assert.IsFalse(catalogSource.Contains("[FromBody] UpdateAccommodationTypeCommand", StringComparison.Ordinal));
        Assert.IsTrue(catalogSource.Contains("[FromBody] UpdateHotelCategoryRequest", StringComparison.Ordinal));
        Assert.IsTrue(catalogSource.Contains("[FromBody] UpdateAccommodationPlacementRuleRequest", StringComparison.Ordinal));
    }

    [TestMethod]
    public void Geography_http_inputs_are_contract_types()
    {
        var controllerDirectory = Path.Combine(
            WorkspaceRoot,
            "TourCore",
            "TourCore.Admin.Api",
            "Controllers");
        var controllerNames = new[]
        {
            "CountriesController.cs",
            "RegionsController.cs",
            "CitiesController.cs",
            "ResortsController.cs"
        };
        var source = string.Join(
            '\n',
            controllerNames.Select(name => File.ReadAllText(Path.Combine(controllerDirectory, name))));

        Assert.IsFalse(source.Contains("[FromBody] CreateCountryCommand", StringComparison.Ordinal));
        Assert.IsFalse(source.Contains("[FromBody] UpdateCountryCommand", StringComparison.Ordinal));
        Assert.IsFalse(source.Contains("[FromBody] CreateRegionCommand", StringComparison.Ordinal));
        Assert.IsFalse(source.Contains("[FromBody] UpdateRegionCommand", StringComparison.Ordinal));
        Assert.IsFalse(source.Contains("[FromBody] CreateCityCommand", StringComparison.Ordinal));
        Assert.IsFalse(source.Contains("[FromBody] UpdateCityCommand", StringComparison.Ordinal));
        Assert.IsFalse(source.Contains("[FromBody] CreateResortCommand", StringComparison.Ordinal));
        Assert.IsFalse(source.Contains("[FromBody] UpdateResortCommand", StringComparison.Ordinal));
        Assert.IsTrue(source.Contains("[FromBody] UpdateCountryRequest", StringComparison.Ordinal));
        Assert.IsTrue(source.Contains("[FromBody] UpdateRegionRequest", StringComparison.Ordinal));
        Assert.IsTrue(source.Contains("[FromBody] UpdateCityRequest", StringComparison.Ordinal));
        Assert.IsTrue(source.Contains("[FromBody] UpdateResortRequest", StringComparison.Ordinal));
    }

    [TestMethod]
    public void Aviation_http_inputs_are_contract_types()
    {
        var controllerDirectory = Path.Combine(
            WorkspaceRoot,
            "TourCore",
            "TourCore.Admin.Api",
            "Controllers");
        var controllerNames = new[]
        {
            "AirClassesController.cs",
            "AircraftsController.cs",
            "AirlinesController.cs",
            "AirportsController.cs",
            "ChartersController.cs",
            "CharterSeasonsController.cs"
        };
        var source = string.Join(
            '\n',
            controllerNames.Select(name => File.ReadAllText(Path.Combine(controllerDirectory, name))));

        Assert.IsFalse(source.Contains("[FromBody] CreateAirClassCommand", StringComparison.Ordinal));
        Assert.IsFalse(source.Contains("[FromBody] UpdateAircraftCommand", StringComparison.Ordinal));
        Assert.IsFalse(source.Contains("[FromBody] CreateCharterCommand", StringComparison.Ordinal));
        Assert.IsFalse(source.Contains("[FromBody] UpdateCharterSeasonCommand", StringComparison.Ordinal));
        Assert.IsTrue(source.Contains("[FromBody] UpdateAirClassRequest", StringComparison.Ordinal));
        Assert.IsTrue(source.Contains("[FromBody] UpdateAircraftRequest", StringComparison.Ordinal));
        Assert.IsTrue(source.Contains("[FromBody] UpdateAirlineRequest", StringComparison.Ordinal));
        Assert.IsTrue(source.Contains("[FromBody] UpdateAirportRequest", StringComparison.Ordinal));
        Assert.IsTrue(source.Contains("[FromBody] UpdateCharterRequest", StringComparison.Ordinal));
        Assert.IsTrue(source.Contains("[FromBody] UpdateCharterSeasonRequest", StringComparison.Ordinal));
    }

    [TestMethod]
    public void Bus_http_inputs_are_contract_types()
    {
        var controllerDirectory = Path.Combine(
            WorkspaceRoot,
            "TourCore",
            "TourCore.Admin.Api",
            "Controllers");
        var controllerNames = new[]
        {
            "BusTransfersController.cs",
            "BusTransferPointsController.cs",
            "BusSchedulesController.cs"
        };
        var source = string.Join(
            '\n',
            controllerNames.Select(name => File.ReadAllText(Path.Combine(controllerDirectory, name))));

        Assert.IsFalse(source.Contains("[FromBody] CreateBusTransferCommand", StringComparison.Ordinal));
        Assert.IsFalse(source.Contains("[FromBody] UpdateBusTransferPointCommand", StringComparison.Ordinal));
        Assert.IsFalse(source.Contains("[FromBody] UpdateBusScheduleCommand", StringComparison.Ordinal));
        Assert.IsTrue(source.Contains("[FromBody] UpdateBusTransferRequest", StringComparison.Ordinal));
        Assert.IsTrue(source.Contains("[FromBody] UpdateBusTransferPointRequest", StringComparison.Ordinal));
        Assert.IsTrue(source.Contains("[FromBody] UpdateBusScheduleRequest", StringComparison.Ordinal));
    }

    [TestMethod]
    public void Railway_http_inputs_are_contract_types()
    {
        var controllerDirectory = Path.Combine(
            WorkspaceRoot,
            "TourCore",
            "TourCore.Admin.Api",
            "Controllers");
        var controllerNames = new[]
        {
            "RailwayTransfersController.cs",
            "TrainSchedulesController.cs"
        };
        var source = string.Join(
            '\n',
            controllerNames.Select(name => File.ReadAllText(Path.Combine(controllerDirectory, name))));

        Assert.IsFalse(source.Contains("[FromBody] CreateRailwayTransferCommand", StringComparison.Ordinal));
        Assert.IsFalse(source.Contains("[FromBody] UpdateTrainScheduleCommand", StringComparison.Ordinal));
        Assert.IsTrue(source.Contains("[FromBody] UpdateRailwayTransferRequest", StringComparison.Ordinal));
        Assert.IsTrue(source.Contains("[FromBody] UpdateTrainScheduleRequest", StringComparison.Ordinal));
    }

    [TestMethod]
    public void Transfer_http_inputs_are_contract_types()
    {
        var controllerDirectory = Path.Combine(
            WorkspaceRoot,
            "TourCore",
            "TourCore.Admin.Api",
            "Controllers");
        var controllerNames = new[] { "TransfersController.cs", "TransferDirectionsController.cs" };
        var source = string.Join(
            '\n',
            controllerNames.Select(name => File.ReadAllText(Path.Combine(controllerDirectory, name))));

        Assert.IsFalse(source.Contains("[FromBody] CreateTransferCommand", StringComparison.Ordinal));
        Assert.IsFalse(source.Contains("[FromBody] UpdateTransferDirectionCommand", StringComparison.Ordinal));
        Assert.IsTrue(source.Contains("[FromBody] UpdateTransferRequest", StringComparison.Ordinal));
        Assert.IsTrue(source.Contains("[FromBody] UpdateTransferDirectionRequest", StringComparison.Ordinal));
    }

    [TestMethod]
    public void Transport_and_seating_http_inputs_are_contract_types()
    {
        var directory = Path.Combine(WorkspaceRoot, "TourCore", "TourCore.Admin.Api", "Controllers");
        var names = new[] { "TransportsController.cs", "VehiclePlansController.cs", "SeatingCellsController.cs" };
        var source = string.Join('\n', names.Select(name => File.ReadAllText(Path.Combine(directory, name))));
        Assert.IsFalse(source.Contains("[FromBody] UpdateTransportCommand", StringComparison.Ordinal));
        Assert.IsFalse(source.Contains("[FromBody] UpdateVehiclePlanCommand", StringComparison.Ordinal));
        Assert.IsFalse(source.Contains("[FromBody] UpdateSeatingCellCommand", StringComparison.Ordinal));
        Assert.IsTrue(source.Contains("[FromBody] UpdateTransportRequest", StringComparison.Ordinal));
        Assert.IsTrue(source.Contains("[FromBody] UpdateVehiclePlanRequest", StringComparison.Ordinal));
        Assert.IsTrue(source.Contains("[FromBody] UpdateSeatingCellRequest", StringComparison.Ordinal));
    }

    [TestMethod]
    public void Finance_http_inputs_are_contract_types()
    {
        var directory = Path.Combine(WorkspaceRoot, "TourCore", "TourCore.Admin.Api", "Controllers");
        var names = new[] { "RatesController.cs", "RealCoursesController.cs" };
        var source = string.Join('\n', names.Select(name => File.ReadAllText(Path.Combine(directory, name))));
        Assert.IsFalse(source.Contains("[FromBody] UpdateRateCommand", StringComparison.Ordinal));
        Assert.IsFalse(source.Contains("[FromBody] UpdateRealCourseCommand", StringComparison.Ordinal));
        Assert.IsTrue(source.Contains("[FromBody] UpdateRateRequest", StringComparison.Ordinal));
        Assert.IsTrue(source.Contains("[FromBody] UpdateRealCourseRequest", StringComparison.Ordinal));
    }

    [TestMethod]
    public void Service_type_http_inputs_are_contract_types()
    {
        var path = Path.Combine(
            WorkspaceRoot, "TourCore", "TourCore.Admin.Api", "Controllers", "ServiceTypesController.cs");
        var source = File.ReadAllText(path);
        Assert.IsFalse(source.Contains("[FromBody] UpdateServiceTypeCommand", StringComparison.Ordinal));
        Assert.IsTrue(source.Contains("[FromBody] UpdateServiceTypeRequest", StringComparison.Ordinal));
    }

    [TestMethod]
    public void Service_type_validators_use_typed_field_errors()
    {
        var directory = Path.Combine(
            WorkspaceRoot,
            "TourCore",
            "src",
            "TourCore.Catalog.Application",
            "Services",
            "ServiceTypes",
            "Validators");
        var source = string.Join('\n', SourceFiles(directory).Select(File.ReadAllText));

        Assert.IsTrue(source.Contains(
            "IReadOnlyDictionary<string, string[]>",
            StringComparison.Ordinal));
        Assert.IsFalse(source.Contains("IReadOnlyCollection<string>", StringComparison.Ordinal));
        Assert.IsFalse(source.Contains("is required.", StringComparison.Ordinal));
        Assert.IsFalse(source.Contains("characters or less.", StringComparison.Ordinal));
    }

    [TestMethod]
    public void TourCore_tests_use_central_mstest_sdk_and_mtp()
    {
        var tourCoreRoot = Path.Combine(WorkspaceRoot, "TourCore");
        var testProjects = Directory.EnumerateFiles(
                Path.Combine(tourCoreRoot, "tests"),
                "*.csproj",
                SearchOption.AllDirectories)
            .ToArray();
        var violations = testProjects
            .Where(path =>
            {
                var source = File.ReadAllText(path);
                return !source.Contains("<Project Sdk=\"MSTest.Sdk\">", StringComparison.Ordinal) ||
                       source.Contains("Microsoft.NET.Test.Sdk", StringComparison.Ordinal) ||
                       source.Contains("MSTest.TestAdapter", StringComparison.Ordinal) ||
                       source.Contains("MSTest.TestFramework", StringComparison.Ordinal);
            })
            .Select(Relative)
            .ToArray();
        using var globalJson = JsonDocument.Parse(File.ReadAllText(Path.Combine(
            tourCoreRoot,
            "global.json")));

        CollectionAssert.AreEqual(Array.Empty<string>(), violations);
        Assert.AreEqual(
            "Microsoft.Testing.Platform",
            globalJson.RootElement.GetProperty("test").GetProperty("runner").GetString());
        Assert.AreEqual(
            "4.5.3",
            globalJson.RootElement.GetProperty("msbuild-sdks").GetProperty("MSTest.Sdk").GetString());
    }

    private static IEnumerable<string> ProductionProjects() =>
        Directory.EnumerateFiles(WorkspaceRoot, "*.csproj", SearchOption.AllDirectories)
            .Where(IsInScope)
            .Where(path => !ProjectName(path).EndsWith(".Tests", StringComparison.Ordinal));

    private static IEnumerable<string> ProductionAppSettings() =>
        Directory.EnumerateFiles(WorkspaceRoot, "appsettings.json", SearchOption.AllDirectories)
            .Where(IsInScope);

    private static IEnumerable<string> ControllerFiles() => new[]
        {
            Path.Combine(WorkspaceRoot, "TourCore", "TourCore.Admin.Api", "Controllers"),
            Path.Combine(WorkspaceRoot, "TourCoreIdentity", "src", "TourCore.Identity.Api", "Controllers"),
            Path.Combine(WorkspaceRoot, "TourCoreSearch", "src", "TourCore.Search.Api", "Controllers")
        }
        .SelectMany(SourceFiles);

    private static IEnumerable<string> SourceFiles(string directory) =>
        Directory.EnumerateFiles(directory, "*.cs", SearchOption.AllDirectories)
            .Where(path => !IsGeneratedPath(path));

    private static IEnumerable<string> ProjectReferences(string project)
    {
        var document = XDocument.Load(project);
        return document.Descendants("ProjectReference")
            .Select(reference => reference.Attribute("Include")?.Value)
            .Where(path => !string.IsNullOrWhiteSpace(path))
            .Select(path => Path.GetFileNameWithoutExtension(path!));
    }

    private static bool IsForbiddenReference(string project, string reference)
    {
        if (project == "TourCore.ServiceDefaults")
            return true;
        if (project.EndsWith(".Domain", StringComparison.Ordinal))
            return reference.EndsWith(".Application", StringComparison.Ordinal) ||
                   reference.EndsWith(".Contracts", StringComparison.Ordinal) ||
                   reference.Contains(".Infrastructure", StringComparison.Ordinal) ||
                   reference.EndsWith(".Api", StringComparison.Ordinal) ||
                   reference == "TourCore.ServiceDefaults";
        if (project.EndsWith(".Contracts", StringComparison.Ordinal))
            return reference != "TourCore.Shared";
        if (project.EndsWith(".Application", StringComparison.Ordinal) &&
            (reference.Contains(".Infrastructure", StringComparison.Ordinal) ||
             reference.EndsWith(".Api", StringComparison.Ordinal) ||
             reference == "TourCore.ServiceDefaults"))
            return true;
        if (project.Contains(".Infrastructure", StringComparison.Ordinal) &&
            (reference.EndsWith(".Api", StringComparison.Ordinal) ||
             reference == "TourCore.ServiceDefaults"))
            return true;
        if (project.StartsWith("TourCore.Catalog.", StringComparison.Ordinal) &&
            reference.StartsWith("TourCore.Product.", StringComparison.Ordinal))
            return true;
        return project.StartsWith("TourCore.Product.", StringComparison.Ordinal) &&
               (reference.EndsWith(".Catalog.Domain", StringComparison.Ordinal) ||
                reference.EndsWith(".Catalog.Application", StringComparison.Ordinal));
    }

    private static void InspectConfiguration(
        JsonElement element,
        string prefix,
        string file,
        ICollection<string> violations)
    {
        if (element.ValueKind != JsonValueKind.Object)
            return;

        foreach (var property in element.EnumerateObject())
        {
            var key = string.IsNullOrEmpty(prefix)
                ? property.Name
                : $"{prefix}:{property.Name}";
            if ((property.Name.Equals("Password", StringComparison.OrdinalIgnoreCase) ||
                 property.Name.Equals("SigningKey", StringComparison.OrdinalIgnoreCase)) &&
                property.Value.ValueKind == JsonValueKind.String &&
                !string.IsNullOrEmpty(property.Value.GetString()))
                violations.Add($"{file}: {key} contains a tracked secret");
            if (property.Name.Equals(
                    "AllowUntrustedDevelopmentCertificates",
                    StringComparison.OrdinalIgnoreCase) &&
                property.Value.ValueKind == JsonValueKind.True)
                violations.Add($"{file}: {key} enables TLS bypass");

            InspectConfiguration(property.Value, key, file, violations);
        }
    }

    private static bool IsInScope(string path) =>
        !path.Contains("TourCorePricing", StringComparison.OrdinalIgnoreCase) &&
        !IsGeneratedPath(path);

    private static bool IsGeneratedPath(string path) =>
        path.Contains($"{Path.DirectorySeparatorChar}bin{Path.DirectorySeparatorChar}", StringComparison.OrdinalIgnoreCase) ||
        path.Contains($"{Path.DirectorySeparatorChar}obj{Path.DirectorySeparatorChar}", StringComparison.OrdinalIgnoreCase);

    private static string ProjectName(string path) =>
        Path.GetFileNameWithoutExtension(path);

    private static string Relative(string path) =>
        Path.GetRelativePath(WorkspaceRoot, path);

    private static string FindWorkspaceRoot()
    {
        var directory = new DirectoryInfo(AppContext.BaseDirectory);
        while (directory is not null)
        {
            if (File.Exists(Path.Combine(directory.FullName, "AGENTS.md")) &&
                File.Exists(Path.Combine(directory.FullName, "docs", "ARCHITECTURE.md")))
                return directory.FullName;
            directory = directory.Parent;
        }

        throw new InvalidOperationException("TravelCore workspace root was not found.");
    }
}
