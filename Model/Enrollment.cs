namespace TAFEEnrollmentSystem.Model
{
    public class Enrollment
    {
        // Date when the student enrolled in the subject
        public DateTime DateEnrolled { get; set; }

        // Grade received for the subject
        public string Grade { get; set; }

        // Semester of the enrollment
        public string Semester { get; set; }

         // Student who is enrolled
        public Student Student { get; set; }

        // Subject that the student enrolled in
        public Subject Subject { get; set; }

        // Default values
        private static readonly DateTime DEFAULT_DATEENROLLED = DateTime.Now;
        private const string DEFAULT_GRADE = "No grade provided";
        private const string DEFAULT_SEMESTER = "No semester provided";

        // Default constructor
        public Enrollment()
        {
            DateEnrolled = DEFAULT_DATEENROLLED;
            Grade = DEFAULT_GRADE;
            Semester = DEFAULT_SEMESTER;
            Student = new Student();
            Subject = new Subject();
        }

        // Constructor with parameters
        public Enrollment(DateTime dateEnrolled, string grade, string semester, Student student, Subject subject)
        {
            DateEnrolled = dateEnrolled;
            Grade = grade;
            Semester = semester;
            Student = student;
            Subject = subject;
        }

        // Returns enrollment information as a string
        public override string ToString()
        {
            return 
            "Date Enrolled: " + DateEnrolled +
            "\nGrade: " + Grade +
            "\nSemester: " + Semester +
            "\n" + Student +
            "\n" + Subject;
        }
    }
}