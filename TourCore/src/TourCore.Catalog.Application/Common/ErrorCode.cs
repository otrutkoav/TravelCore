namespace TourCore.Application.Common.Errors
{
    public static class ErrorCode
    {
        public const string HotelExtraTypeNotFound = "hotel_extra_type_not_found";
        public const string HotelExtraOfferNotFound = "hotel_extra_offer_not_found";
        public const string HotelExtraTypeRevisionConflict = "hotel_extra_type_revision_conflict";
        public const string HotelExtraOfferRevisionConflict = "hotel_extra_offer_revision_conflict";
        public const string HotelExtraTypeDisabled = "hotel_extra_type_disabled";
        public const string HotelExtraOfferIdentity = "hotel_extra_offer_identity";
        public const string HotelExtraTypeCodeExists = "hotel_extra_type_code_exists";
        public const string HotelExtraOfferExists = "hotel_extra_offer_exists";

        public const string InsuranceInvalidRisks = "insurance_invalid_risks";
        public const string InsuranceInvalidAmounts = "insurance_invalid_amounts";
        public const string VisaDocumentNotFound = "visa_document_not_found";
        public const string VisaDeadlineNotFound = "visa_deadline_not_found";
        public const string VisaDocumentRevisionConflict = "visa_document_revision_conflict";
        public const string VisaDeadlineRevisionConflict = "visa_deadline_revision_conflict";
        public const string VisaDeadlineExists = "visa_deadline_exists";
        public const string VisaInvalidCountries = "visa_invalid_countries";
        public const string VisaCountryInUse = "visa_country_in_use";
        public const string VisaInvalidService = "visa_invalid_service";
        public const string VisaInvalidSubmission = "visa_invalid_submission";
        public const string VisaCountryRequired = "visa_country_required";

        public const string ServiceParametersInvalid = "service_parameters_invalid";
        public const string ServiceParametersInUse = "service_parameters_in_use";
        public const string ServiceVariantInvalid = "service_variant_invalid";
        public const string ServiceVariantDisabled = "service_variant_disabled";
        public const string ServiceVariantNotFound = "service_variant_not_found";
        public const string ServiceItemDisabled = "service_item_disabled";

        public const string ServiceItemNotFound = "service_item_not_found";
        public const string ServiceItemRevisionConflict = "service_item_revision_conflict";
        public const string ServiceItemCodeExists = "service_item_code_exists";
        public const string ServiceItemInvalidClass = "service_item_invalid_class";
        public const string ServiceItemCityMismatch = "service_item_city_mismatch";
        public const string ServiceItemInvalidInterval = "service_item_invalid_interval";
        public const string ExcursionNotFound = "excursion_not_found";
        public const string ExcursionRevisionConflict = "excursion_revision_conflict";
        public const string ExcursionCodeExists = "excursion_code_exists";
        public const string ExcursionInvalidLinks = "excursion_invalid_links";
        public const string ExcursionTransportRequired = "excursion_transport_required";

        public const string PartnerNotFound = "partner_not_found";
        public const string PartnerGroupNotFound = "partner_group_not_found";
        public const string PartnerGroupDisabled = "partner_group_disabled";
        public const string PartnerRevisionConflict = "partner_revision_conflict";
        public const string PartnerGroupRevisionConflict = "partner_group_revision_conflict";
        public const string PartnerCodeExists = "partner_code_exists";
        public const string PartnerRolesInvalid = "partner_roles_invalid";

        // ============================================================
        // Общие коды ошибок (используются во всем API)
        // ============================================================
        public const string ValidationError = "validation_error";
        public const string NotFound = "not_found";
        public const string Conflict = "conflict";
        public const string DomainError = "domain_error";
        public const string InternalError = "internal_error";

        // ============================================================
        // Коды ошибок валидации (универсальные для всех сущностей)
        // Используются в validators
        // ============================================================
        public const string Required = "required";
        public const string MaxLength = "max_length";
        public const string ExactLength = "exact_length";
        public const string GreaterThanZero = "greater_than_zero";
        public const string Negative = "negative";

        // ============================================================
        // Специфичные коды по сущностям (business errors)
        // Используются в handlers / domain
        // ============================================================

        // Country
        public const string CountryNotFound = "country_not_found";
        public const string CountryCodeExists = "country_code_exists";
        public const string CountryIsoCode2Exists = "country_iso_code2_exists";
        public const string CountryIsoCode3Exists = "country_iso_code3_exists";
        public const string CountryRevisionConflict = "country_revision_conflict";

        // City
        public const string CityNotFound = "city_not_found";
        public const string CityCodeExists = "city_code_exists";
        public const string CityRevisionConflict = "city_revision_conflict";
        public const string RegionNotFound = "region_not_found";
        public const string RegionCountryMismatch = "region_country_mismatch";

        // Region
        public const string RegionCodeExists = "region_code_exists";
        public const string RegionRevisionConflict = "region_revision_conflict";

        public const string GeoPointClassNotFound = "geo_point_class_not_found";
        public const string GeoPointClassNameExists = "geo_point_class_name_exists";
        public const string GeoPointClassRevisionConflict = "geo_point_class_revision_conflict";
        public const string GeoPointClassInUse = "geo_point_class_in_use";
        public const string GeoPointNotFound = "geo_point_not_found";
        public const string GeoPointNameExists = "geo_point_name_exists";
        public const string GeoPointRevisionConflict = "geo_point_revision_conflict";

        // Resort
        public const string ResortNotFound = "resort_not_found";
        public const string ResortNameExists = "resort_name_exists";
        public const string ResortRevisionConflict = "resort_revision_conflict";

        // Hotel
        public const string HotelNotFound = "hotel_not_found";
        public const string HotelCodeExists = "hotel_code_exists";
        public const string HotelRevisionConflict = "hotel_revision_conflict";

        // MealType
        public const string MealTypeNotFound = "meal_type_not_found";
        public const string MealTypeCodeExists = "meal_type_code_exists";
        public const string MealTypeGlobalCodeExists = "meal_type_global_code_exists";
        public const string MealTypeRevisionConflict = "meal_type_revision_conflict";

        // RoomCategory
        public const string RoomCategoryNotFound = "room_category_not_found";
        public const string RoomCategoryCodeExists = "room_category_code_exists";
        public const string RoomCategoryRevisionConflict = "room_category_revision_conflict";

        // RoomType
        public const string RoomTypeNotFound = "room_type_not_found";
        public const string RoomTypeCodeExists = "room_type_code_exists";
        public const string RoomTypeRevisionConflict = "room_type_revision_conflict";

        // AccommodationType
        public const string AccommodationTypeNotFound = "accommodation_type_not_found";
        public const string AccommodationTypeCodeExists = "accommodation_type_code_exists";
        public const string AccommodationTypeRevisionConflict = "accommodation_type_revision_conflict";
        public const string AgeRangeInvalid = "age_range_invalid";

        // HotelCategory
        public const string HotelCategoryNotFound = "hotel_category_not_found";
        public const string HotelCategoryNameExists = "hotel_category_name_exists";
        public const string HotelCategoryGlobalCodeExists = "hotel_category_global_code_exists";
        public const string HotelCategoryRevisionConflict = "hotel_category_revision_conflict";

        // Rate
        public const string RateNotFound = "rate_not_found";
        public const string RateCodeExists = "rate_code_exists";
        public const string RateIsoCodeExists = "rate_iso_code_exists";

        // RealCourse
        public const string RealCourseNotFound = "real_course_not_found";
        public const string RealCourseExists = "real_course_exists";
        public const string FromRateNotFound = "from_rate_not_found";
        public const string ToRateNotFound = "to_rate_not_found";
        public const string SameRateCodes = "same_rate_codes";
        public const string DateRangeInvalid = "date_range_invalid";

        // AirClass
        public const string AirClassNotFound = "air_class_not_found";
        public const string AirClassCodeExists = "air_class_code_exists";
        public const string AirClassRevisionConflict = "air_class_revision_conflict";

        // Aircraft
        public const string AircraftNotFound = "aircraft_not_found";
        public const string AircraftCodeExists = "aircraft_code_exists";
        public const string AircraftRevisionConflict = "aircraft_revision_conflict";

        // Airline
        public const string AirlineNotFound = "airline_not_found";
        public const string AirlineCodeExists = "airline_code_exists";
        public const string AirlineIcaoCodeExists = "airline_icao_code_exists";
        public const string AirlineRevisionConflict = "airline_revision_conflict";

        // Airport
        public const string AirportNotFound = "airport_not_found";
        public const string AirportCodeExists = "airport_code_exists";
        public const string AirportIcaoCodeExists = "airport_icao_code_exists";
        public const string AirportRevisionConflict = "airport_revision_conflict";

        // ============================================================
        // Общие коды для маршрутов (авиа, автобус и т.д.)
        // ============================================================
        public const string DepartureCityNotFound = "departure_city_not_found";
        public const string ArrivalCityNotFound = "arrival_city_not_found";
        public const string SameCities = "same_cities";

        // Charter
        public const string CharterNotFound = "charter_not_found";
        public const string CharterRevisionConflict = "charter_revision_conflict";
        public const string DepartureAirportNotFound = "departure_airport_not_found";
        public const string ArrivalAirportNotFound = "arrival_airport_not_found";

        // CharterSeason
        public const string CharterSeasonNotFound = "charter_season_not_found";
        public const string CharterSeasonRevisionConflict = "charter_season_revision_conflict";

        // BusTransfer
        public const string BusTransferNotFound = "bus_transfer_not_found";
        public const string DepartureCountryNotFound = "departure_country_not_found";
        public const string ArrivalCountryNotFound = "arrival_country_not_found";
        public const string DepartureCityCountryMismatch = "departure_city_country_mismatch";
        public const string ArrivalCityCountryMismatch = "arrival_city_country_mismatch";

        // BusTransferPoint
        public const string BusTransferPointNotFound = "bus_transfer_point_not_found";

        // BusSchedule
        public const string BusScheduleNotFound = "bus_schedule_not_found";

        // RailwayTransfer
        public const string RailwayTransferNotFound = "railway_transfer_not_found";

        // TrainSchedule
        public const string TrainScheduleNotFound = "train_schedule_not_found";

        // Transport
        public const string TransportNotFound = "transport_not_found";

        // Transfer
        public const string TransferNotFound = "transfer_not_found";
        public const string TransferDirectionNotFound = "transfer_direction_not_found";

        // Seating
        public const string SeatingCellNotFound = "seating_cell_not_found";
        public const string VehiclePlanNotFound = "vehicle_plan_not_found";

        // AccommodationPlacementRule
        public const string AccommodationPlacementRuleNotFound = "accommodation_placement_rule_not_found";
        public const string AccommodationPlacementRuleAgeRangeNotFound = "accommodation_placement_rule_age_range_not_found";
        public const string AccommodationPlacementRuleRevisionConflict = "accommodation_placement_rule_revision_conflict";

        // Bus
        public const string BusTransferRevisionConflict = "bus_transfer_revision_conflict";
        public const string BusTransferPointRevisionConflict = "bus_transfer_point_revision_conflict";
        public const string BusScheduleRevisionConflict = "bus_schedule_revision_conflict";

        // ServiceType
        public const string ServiceTypeProtected = "service_type_protected";
        public const string ServiceTypeInvalidRouteMode = "service_type_invalid_route_mode";
        public const string ServiceTypeInUse = "service_type_in_use";
        public const string RateRevisionConflict = "rate_revision_conflict";
        public const string RealCourseRevisionConflict = "real_course_revision_conflict";

        public const string TransportRevisionConflict = "transport_revision_conflict";
        public const string VehiclePlanRevisionConflict = "vehicle_plan_revision_conflict";
        public const string SeatingCellRevisionConflict = "seating_cell_revision_conflict";

        public const string TransferRevisionConflict = "transfer_revision_conflict";
        public const string TransferDirectionRevisionConflict = "transfer_direction_revision_conflict";

        public const string RailwayTransferRevisionConflict = "railway_transfer_revision_conflict";
        public const string TrainScheduleRevisionConflict = "train_schedule_revision_conflict";

        public const string ServiceTypeNotFound = "service_type_not_found";
        public const string ServiceTypeRevisionConflict = "service_type_revision_conflict";
        public const string ServiceTypeCodeExists = "service_type_code_exists";

    }
}
