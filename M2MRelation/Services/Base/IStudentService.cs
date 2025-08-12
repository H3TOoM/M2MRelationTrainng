using M2MRelation.DTOs;
using M2MRelation.Models;

namespace M2MRelation.Services.Base
{
    public interface IStudentService
    {
        Task<IEnumerable<Student>> GetAllStudentsAsync();
        Task<IEnumerable<StudentWithCoursesDto>> GetAllStudentsWithCoursesAsync();
        Task<Student> GetStudentByIdAsync(int id);
        Task<Student> CreateStudentAsync(StudentDto dto);
        Task<Student> UpdateStudentAsync(int id, StudentDto dto);
        Task <string> DeleteStudentAsync(int id);
    }
}
