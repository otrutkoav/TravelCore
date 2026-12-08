using TourCore.Search.Contracts;

namespace TourCore.Search.Application;

public sealed class SearchValidationException(Dictionary<string, string[]> errors) : Exception("Search request is invalid.")
{
    public IReadOnlyDictionary<string, string[]> Errors { get; } = errors;
}

public static class TourSearchValidator
{
    public static void Validate(TourSearchRequest request)
    {
        var errors = new Dictionary<string, string[]>();
        ValidateIds(request.TourIds, "TourIds", 100, errors);
        ValidateIds(request.TourTypeIds, "TourTypeIds", 50, errors);
        ValidateIds(request.Departure.CityIds, "Departure.CityIds", 50, errors);
        if (request.StartDates.Length is < 1 or > 31) errors["StartDates"] = ["Передайте от 1 до 31 даты начала тура."];
        if (request.DurationsInNights.Length is < 1 or > 20 || request.DurationsInNights.Any(x => x is < 1 or > 60))
            errors["DurationsInNights"] = ["Передайте от 1 до 20 продолжительностей от 1 до 60 ночей."];
        if (request.Destination.Countries.Length == 0)
            errors["Destination.Countries"] = ["Выберите хотя бы одну страну назначения."];
        else
        {
            if (request.Destination.Countries.Length > 20)
                errors["Destination.Countries"] = ["Количество стран назначения не должно превышать 20."];
            if (request.Destination.Countries.Any(x => x.CountryId <= 0))
                errors["Destination.Countries.CountryId"] = ["Идентификатор страны назначения должен быть положительным."];
            if (request.Destination.Countries.GroupBy(x => x.CountryId).Any(x => x.Count() > 1))
                errors["Destination.Countries"] = ["Одна страна назначения не должна передаваться несколько раз."];
            if (request.Destination.Countries.Any(x => x.CityIds.Any(id => id <= 0) || x.CityIds.Distinct().Count() != x.CityIds.Length))
                errors["Destination.Countries.CityIds"] = ["Идентификаторы городов должны быть положительными и не должны повторяться."];
            if (request.Destination.Countries.Any(x => x.CityIds.Length > 100))
                errors["Destination.Countries.CityIds"] = ["Для одной страны можно передать не более 100 городов."];
        }
        if (request.Departure.CityIds.Length == 0 && !request.Departure.IncludeToursWithoutRouteServices)
            errors["Departure"] = ["Выберите город отправления или включите туры без перелёта/переезда."];
        if (request.Tourists.Adults is < 1 or > 20) errors["Tourists.Adults"] = ["Количество взрослых должно быть от 1 до 20."];
        if (request.Tourists.Children.Length > 10 || request.Tourists.Children.Any(x => x.Age is < 0 or > 17))
            errors["Tourists.Children"] = ["Возраст ребёнка должен быть от 0 до 17 лет; детей может быть не больше 10."];
        if (request.Page < 1) errors["Page"] = ["Номер страницы начинается с 1."];
        if (request.PageSize is < 1 or > 100) errors["PageSize"] = ["Размер страницы должен быть от 1 до 100."];
        if (errors.Count > 0) throw new SearchValidationException(errors);
    }

    private static void ValidateIds(
        int[] values,
        string field,
        int maximumCount,
        IDictionary<string, string[]> errors)
    {
        if (values.Length > maximumCount)
        {
            errors[field] = [$"Можно передать не более {maximumCount} идентификаторов."];
            return;
        }

        if (values.Any(value => value <= 0) || values.Distinct().Count() != values.Length)
            errors[field] = ["Идентификаторы должны быть положительными и не должны повторяться."];
    }
}

public static class SearchFilterRequestValidator
{
    public static void Validate(int[] countryIds)
    {
        var errors = new Dictionary<string, string[]>();
        if (countryIds.Length > 20)
            errors["countryIds"] = ["Можно передать не более 20 стран."];
        else if (countryIds.Any(id => id <= 0) ||
                 countryIds.Distinct().Count() != countryIds.Length)
            errors["countryIds"] = ["Идентификаторы стран должны быть положительными и не должны повторяться."];

        if (errors.Count > 0)
            throw new SearchValidationException(errors);
    }
}
