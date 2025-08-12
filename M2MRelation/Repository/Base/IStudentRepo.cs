using M2MRelation.DTOs;

namespace M2MRelation.Repository.Base
{
    public interface IStudentRepo
    {
        Task<IEnumerable<StudentWithCoursesDto>> GetAllStudentsWithCoursesAsync();
    }
}
