using M2MRelation.DTOs;
using M2MRelation.Models;
using M2MRelation.Repository.Base;
using M2MRelation.Services.Base;

namespace M2MRelation.Services
{
    public class StudentService : IStudentService
    {
        // Assuming you have a repository or unit of work pattern to handle database operations
        private readonly IUnitOfWork _unitOfWork;
        private readonly IRepository<Student> _studentRepository;
        private readonly IStudentRepo _studentRepo;
        public StudentService(IUnitOfWork unitOfWork, IRepository<Student> studentRepository, IStudentRepo studentRepo)
        {
            _unitOfWork = unitOfWork;
            _studentRepository = studentRepository;
            _studentRepo = studentRepo;
        }

        public async Task<Student> CreateStudentAsync(StudentDto dto)
        {

            var student = new Student
            {
                Name = dto.Name,
            };
            var createdStudent =await _studentRepository.CreateAsync(student);
           await _unitOfWork.SaveChangesAsync();
            return createdStudent;

        }

        public async Task<string> DeleteStudentAsync(int id)
        {
            await _studentRepository.DeleteAsync(id);
            await _unitOfWork.SaveChangesAsync();
            return $"Student with Id {id} deleted successfully.";
        }

        public async Task<IEnumerable<Student>> GetAllStudentsAsync()
        {
           var students = await _studentRepository.GetAllAsync();
            if (students == null || !students.Any())
            {
                throw new KeyNotFoundException("No students found.");
            }
            return students;
        }

        public async Task<IEnumerable<StudentWithCoursesDto>> GetAllStudentsWithCoursesAsync()
        {
            var studentsWithCourses = await _studentRepo.GetAllStudentsWithCoursesAsync();
            if (studentsWithCourses == null || !studentsWithCourses.Any())
            {
                throw new KeyNotFoundException("No students found with courses.");
            }
            return studentsWithCourses;
        }

        public async Task<Student> GetStudentByIdAsync(int id)
        {
            var student =await _studentRepository.GetByIdAsync(id);
            if (student == null)
            {
                throw new KeyNotFoundException($"Student with Id {id} not found.");
            }
            return student;
        }

        public async Task<Student> UpdateStudentAsync(int id, StudentDto dto)
        {
           var existingStudent = await _studentRepository.GetByIdAsync(id);
            if (existingStudent == null)
            {
                throw new KeyNotFoundException($"Student with Id {id} not found.");
            }
            existingStudent.Name = dto.Name;
            var updatedStudent = await _studentRepository.UpdateAsync(id, existingStudent);
            await _unitOfWork.SaveChangesAsync();
            return updatedStudent;
        }
    }
}
