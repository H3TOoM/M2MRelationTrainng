namespace M2MRelation.DTOs
{
    public class CourseWithStudentsDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public List<StudentDto> Students { get; set; }
      
    }
}
