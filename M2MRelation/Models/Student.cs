namespace M2MRelation.Models
{
    public class Student
    {
        public int Id { get; set; }
        public string Name { get; set; }

        // Navigation property for many-to-many relationship with Course
        public ICollection<Course> Courses { get; set; } = new List<Course>();
        
       
    }
}
