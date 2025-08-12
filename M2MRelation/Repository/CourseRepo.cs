using M2MRelation.Data;
using M2MRelation.DTOs;
using M2MRelation.Repository.Base;
using Microsoft.EntityFrameworkCore;

namespace M2MRelation.Repository
{
    public class CourseRepo : ICousreRepo
    {
        private readonly AppDbContext _context;
        public CourseRepo(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<CourseWithStudentsDto>> GetAllCoursesWithStudentAsync()
        {
            var coursesWithStudents = await _context.Courses
                .Select(c => new CourseWithStudentsDto
                {
                    Id = c.Id,
                    Name = c.Name,
                    Students = c.Students.Select(s => new StudentDto
                    {
                        Id = s.Id,
                        Name = s.Name
                    }).ToList()
                }).ToListAsync();

            if (coursesWithStudents == null || !coursesWithStudents.Any())
            {
                throw new KeyNotFoundException("No courses found with students.");
            }

            return coursesWithStudents;
        }
    }
}
