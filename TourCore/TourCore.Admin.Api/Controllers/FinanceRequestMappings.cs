using TourCore.Application.Finance.Rates.Commands;
using TourCore.Application.Finance.RealCourses.Commands;
using TourCore.Contracts.Finance.Rates;
using TourCore.Contracts.Finance.RealCourses;

namespace TourCore.Admin.Api.Controllers;
internal static class FinanceRequestMappings
{
    public static CreateRateCommand ToCommand(this CreateRateRequest x) => new()
    {
        Code=x.Code, Name=x.Name, IsoCode=x.IsoCode, IsMain=x.IsMain,
        IsNational=x.IsNational, ShowInSearch=x.ShowInSearch, Symbol=x.Symbol
    };
    public static UpdateRateCommand ToCommand(this UpdateRateRequest x, int id) => new()
    {
        Id=id, ExpectedRevision=x.Revision, Code=x.Code, Name=x.Name, IsoCode=x.IsoCode,
        IsMain=x.IsMain, IsNational=x.IsNational, ShowInSearch=x.ShowInSearch, Symbol=x.Symbol
    };
    public static CreateRealCourseCommand ToCommand(this CreateRealCourseRequest x) => new()
    {
        FromRateCode=x.FromRateCode, ToRateCode=x.ToRateCode, Course=x.Course,
        CentralBankCourse=x.CentralBankCourse, DateBeg=x.DateBeg, DateEnd=x.DateEnd
    };
    public static UpdateRealCourseCommand ToCommand(this UpdateRealCourseRequest x, int id) => new()
    {
        Id=id, ExpectedRevision=x.Revision, FromRateCode=x.FromRateCode, ToRateCode=x.ToRateCode,
        Course=x.Course, CentralBankCourse=x.CentralBankCourse, DateBeg=x.DateBeg, DateEnd=x.DateEnd
    };
}
