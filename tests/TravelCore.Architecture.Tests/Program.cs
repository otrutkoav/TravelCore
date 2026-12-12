using TravelCore.Architecture.Tests;

var tests = new WorkspaceArchitectureTests();
var checks = new (string Name, Action Run)[]
{
    (nameof(tests.Service_defaults_is_referenced_only_by_api_projects),
        tests.Service_defaults_is_referenced_only_by_api_projects),
    (nameof(tests.Layer_dependencies_follow_workspace_rules),
        tests.Layer_dependencies_follow_workspace_rules),
    (nameof(tests.Deployable_apis_expose_health_and_development_only_swagger),
        tests.Deployable_apis_expose_health_and_development_only_swagger),
    (nameof(tests.Production_configuration_does_not_contain_secrets_or_tls_bypass),
        tests.Production_configuration_does_not_contain_secrets_or_tls_bypass),
    (nameof(tests.Controllers_do_not_import_domain_entities),
        tests.Controllers_do_not_import_domain_entities),
    (nameof(tests.Admin_controllers_propagate_request_cancellation),
        tests.Admin_controllers_propagate_request_cancellation),
    (nameof(tests.Unit_of_work_delegates_concurrency_conflict_mapping),
        tests.Unit_of_work_delegates_concurrency_conflict_mapping),
    (nameof(tests.Dangerous_certificate_validator_remains_development_guarded),
        tests.Dangerous_certificate_validator_remains_development_guarded),
    (nameof(tests.Public_search_endpoints_are_rate_limited),
        tests.Public_search_endpoints_are_rate_limited),
    (nameof(tests.Deployable_apis_use_common_model_validation_pipeline),
        tests.Deployable_apis_use_common_model_validation_pipeline),
    (nameof(tests.Tour_http_inputs_are_contract_types),
        tests.Tour_http_inputs_are_contract_types),
    (nameof(tests.Hotel_http_inputs_are_contract_types),
        tests.Hotel_http_inputs_are_contract_types),
    (nameof(tests.Geography_http_inputs_are_contract_types),
        tests.Geography_http_inputs_are_contract_types),
    (nameof(tests.Aviation_http_inputs_are_contract_types),
        tests.Aviation_http_inputs_are_contract_types),
    (nameof(tests.Bus_http_inputs_are_contract_types),
        tests.Bus_http_inputs_are_contract_types),
    (nameof(tests.Railway_http_inputs_are_contract_types),
        tests.Railway_http_inputs_are_contract_types),
    (nameof(tests.Transfer_http_inputs_are_contract_types),
        tests.Transfer_http_inputs_are_contract_types),
    (nameof(tests.Transport_and_seating_http_inputs_are_contract_types),
        tests.Transport_and_seating_http_inputs_are_contract_types),
    (nameof(tests.Finance_http_inputs_are_contract_types),
        tests.Finance_http_inputs_are_contract_types),
    (nameof(tests.Service_type_http_inputs_are_contract_types),
        tests.Service_type_http_inputs_are_contract_types),
    (nameof(tests.Service_type_validators_use_typed_field_errors),
        tests.Service_type_validators_use_typed_field_errors)
};

var failed = false;
foreach (var check in checks)
{
    try
    {
        check.Run();
        Console.WriteLine($"PASS {check.Name}");
    }
    catch (Exception exception)
    {
        failed = true;
        Console.Error.WriteLine($"FAIL {check.Name}: {exception.Message}");
    }
}

return failed ? 1 : 0;
