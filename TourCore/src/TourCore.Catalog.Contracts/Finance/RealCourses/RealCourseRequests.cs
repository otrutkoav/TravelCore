using System;
namespace TourCore.Contracts.Finance.RealCourses;
public class CreateRealCourseRequest
{
    public string FromRateCode { get; set; }
    public string ToRateCode { get; set; }
    public decimal? Course { get; set; }
    public decimal? CentralBankCourse { get; set; }
    public DateTime? DateBeg { get; set; }
    public DateTime? DateEnd { get; set; }
}
public sealed class UpdateRealCourseRequest : CreateRealCourseRequest
{
    public long Revision { get; set; }
}
