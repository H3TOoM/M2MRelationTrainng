using M2MRelation.DTOs;
using M2MRelation.Models;

namespace M2MRelation.Services.Base
{
    public interface ICourseService
    {
        Task<IEnumerable<Course>> GetAllCoursesAsync();

        Task<IEnumerable<CourseWithStudentsDto>> GetAllCoursesWithStudentsAsync();
        Task<Course> GetCourseByIdAsync(int id);
        Task<Course> CreateCourseAsync(CourseDto dto);
        Task<Course> UpdateCourseAsync(int id, CourseDto dto);
        Task DeleteCourseAsync(int id);
    }
}
