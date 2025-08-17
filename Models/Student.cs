namespace StudentP.Models
{
    public class Student
    {
        // Unique identifier for the student
        public int Id { get; set; }

        // Full name of the student
        public string FullName { get; set; }

        // Roll or registration number
        public string RollNumber { get; set; }

        // Date of birth
        public DateTime DateOfBirth { get; set; }

        // Email address
        public string Email { get; set; }

        // Phone number
        public string PhoneNumber { get; set; }

        // Current address
        public string Address { get; set; }

        // Department name (e.g., CSE, EEE)
        public string Department { get; set; }

        // Academic year or batch
        public string AcademicYear { get; set; }

        // GPA or CGPA
        public double CGPA { get; set; }

        // Constructor
        public Student()
        {
        }

        // Optional: Display full profile summary
        public string GetProfileSummary()
        {
            return $"Name: {FullName}, Roll: {RollNumber}, Department: {Department}, CGPA: {CGPA:F2}";
        }
    }
}



