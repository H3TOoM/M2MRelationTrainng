using M2MRelation.Data;
using M2MRelation.DTOs;
using M2MRelation.Models;
using M2MRelation.Repository.Base;
using Microsoft.EntityFrameworkCore;

namespace M2MRelation.Repository
{
    public class StudentRepo : IStudentRepo
    {
        private readonly AppDbContext _context;
        public StudentRepo(AppDbContext context)
        {
            _context = context;
        }
        public async Task<IEnumerable<StudentWithCoursesDto>> GetAllStudentsWithCoursesAsync()
        {
            return await _context.Students
                .Include(s => s.Courses)
                .Select(s => new StudentWithCoursesDto
                {
                    Id = s.Id,
                    Name = s.Name,
                    Courses = s.Courses.Select(c => new CourseDto
                    {
                        Id = c.Id,
                        Name = c.Name,

                    }).ToList()
                }).ToListAsync();

        }
    }
}
