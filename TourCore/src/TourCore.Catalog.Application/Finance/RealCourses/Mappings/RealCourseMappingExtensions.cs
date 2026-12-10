using TourCore.Contracts.Finance.RealCourses;
using TourCore.Domain.Finance.Entities;

namespace TourCore.Application.Finance.RealCourses.Mappings
{
    public static class RealCourseMappingExtensions
    {
        public static RealCourseDto ToDto(this RealCourse entity)
        {
            return new RealCourseDto
            {
                Id = entity.Id,
                Revision = entity.Revision,
                FromRateCode = entity.FromRateCode,
                ToRateCode = entity.ToRateCode,
                Course = entity.Course,
                CentralBankCourse = entity.CentralBankCourse,
                DateBeg = entity.DateBeg,
                DateEnd = entity.DateEnd
            };
        }

        public static RealCourseListItemDto ToListItemDto(this RealCourse entity)
        {
            return new RealCourseListItemDto
            {
                Id = entity.Id,
                Revision = entity.Revision,
                FromRateCode = entity.FromRateCode,
                ToRateCode = entity.ToRateCode,
                Course = entity.Course,
                CentralBankCourse = entity.CentralBankCourse,
                DateBeg = entity.DateBeg,
                DateEnd = entity.DateEnd
            };
        }
    }
}
