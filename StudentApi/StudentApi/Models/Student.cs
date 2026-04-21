namespace StudentApi.Models
{
    // Represents a row in the "Students" table
    public class Student
    {
        // Primary Key. EF Core by convention treats 'Id' or '<ClassName>Id' as PK.
        public int Id { get; set; }

        // First name of the student (required in DB if configured later)
        public string FirstName { get; set; } = string.Empty;

        // Last name of the student
        public string LastName { get; set; } = string.Empty;

        // Age of the student
        public int Age { get; set; }
    }
}