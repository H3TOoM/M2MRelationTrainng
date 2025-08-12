using M2MRelation.DTOs;
using M2MRelation.Models;

namespace M2MRelation.Repository.Base
{
    public interface ICousreRepo
    {
        Task<IEnumerable<CourseWithStudentsDto>> GetAllCoursesWithStudentAsync();
       
    }
}
