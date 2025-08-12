namespace M2MRelation.Models
{
    public class Course
    {
        public int Id { get; set; }
        public string Name { get; set; }
        // Navigation property for many-to-many relationship with Student
        public ICollection<Student> Students { get; set; } = new List<Student>();


    }
}
