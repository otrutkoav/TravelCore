namespace TourCore.Domain.Services.Entities;

public static class ServiceTimeInterval
{
    public static bool IsValid(TimeOnly? start, TimeOnly? end, int? endDayOffset)
    {
        if (start == null && end == null)
            return endDayOffset == null;

        return start.HasValue && end.HasValue && endDayOffset >= 0
            && (endDayOffset > 0 || end >= start);
    }
}
