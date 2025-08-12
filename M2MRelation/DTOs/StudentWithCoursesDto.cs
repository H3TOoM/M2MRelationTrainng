namespace M2MRelation.DTOs
{
    public class StudentWithCoursesDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public List<CourseDto> Courses { get; set; }
        
    }
}
