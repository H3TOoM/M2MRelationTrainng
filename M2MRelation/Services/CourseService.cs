using M2MRelation.DTOs;
using M2MRelation.Models;
using M2MRelation.Repository.Base;
using M2MRelation.Services.Base;

namespace M2MRelation.Services
{
    public class CourseService : ICourseService
    {

        // Assuming you have a repository or unit of work pattern to handle database operations
        private readonly IUnitOfWork _unitOfWork;
        private readonly IRepository<Course> _courseRepository;
        private readonly ICousreRepo _courseRepo;
        public CourseService(IUnitOfWork unitOfWork, IRepository<Course> courseRepository , ICousreRepo courseRepo)
        {
            _unitOfWork = unitOfWork;
            _courseRepository = courseRepository;
            _courseRepo = courseRepo;
        }

        public async Task<Course> CreateCourseAsync(CourseDto dto)
        {
            var course = new Course
            {
                Name = dto.Name,
            };

            var createdCourse = await _courseRepository.CreateAsync(course);
            await _unitOfWork.SaveChangesAsync();

            return createdCourse;

        }

        public async Task DeleteCourseAsync(int id)
        {
            var course = await _courseRepository.GetByIdAsync(id);
            if (course == null)
            {
                throw new KeyNotFoundException($"Course with Id {id} not found.");
            }
            await _courseRepository.DeleteAsync(id);
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task<IEnumerable<Course>> GetAllCoursesAsync()
        {
            var courses = await _courseRepository.GetAllAsync();
            if (courses == null || !courses.Any())
            {
                throw new KeyNotFoundException("No courses found.");
            }
            return courses;
        }

        public async Task<IEnumerable<CourseWithStudentsDto>> GetAllCoursesWithStudentsAsync()
        {
            var coursesWithStudents =await _courseRepo.GetAllCoursesWithStudentAsync();
            if (coursesWithStudents == null || !coursesWithStudents.Any())
            {
                throw new KeyNotFoundException("No courses found with students.");
            }

            return coursesWithStudents;
        }

        public async Task<Course> GetCourseByIdAsync(int id)
        {
            var course = await _courseRepository.GetByIdAsync(id);
            if (course == null)
            {
                throw new KeyNotFoundException($"Course with Id {id} not found.");
            }
            return course;
        }

        public async Task<Course> UpdateCourseAsync(int id, CourseDto dto)
        {
            var existingCourse = await _courseRepository.GetByIdAsync(id);
            if (existingCourse == null)
            {
                throw new KeyNotFoundException($"Course with Id {id} not found.");
            }

           
            existingCourse.Name = dto.Name;
            var updatedCourse = await _courseRepository.UpdateAsync(id, existingCourse);
            await _unitOfWork.SaveChangesAsync();

            return updatedCourse;

        }
    }
}
