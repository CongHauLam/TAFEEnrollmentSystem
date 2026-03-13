using System;
using TAFEEnrollmentSystem.Model;
class Program
{
    static void Main(string[] args)
    {
        // Create an address
        Address addr = new Address("160", "Rundle Mall", "Adelaide", "5000", "SA");

        // Create students
        Student s1 = new Student("S001","IT",DateTime.Now,"Cong Hau Lam","conghaulam@email.com","0406026464",addr);
        Student s2 = new Student("S001","IT",DateTime.Now,"Cong Hau Lam","conghaulam@email.com","0406026464",addr);
        Student s3 = new Student("S002","IT",DateTime.Now,"Junifer Felipe","Juniferfelipe@email.com","040309756",addr);
        
        // Create a subject
        Subject subject = new Subject("ICTPRG547", "Apply advanced programming skills in another language", 400);

        // Create enrollment
        Enrollment enroll = new Enrollment(DateTime.Now, "Pass", "2026S1", s1, subject);

        // Display objects
        Console.WriteLine("\nStudent:");
        Console.WriteLine(s1.ToString());

        Console.WriteLine("\nSubject:");
        Console.WriteLine(subject.ToString());

        Console.WriteLine("\nEnrollment:");
        Console.WriteLine(enroll.ToString());

        // Testing equality and operators
        Console.WriteLine("\nTesting Student equality:");

        Console.WriteLine("\nStudent 1: " + s1);

        Console.WriteLine("\nStudent 2: " + s2);

        Console.WriteLine("\nStudent 3: " + s3);

        Console.WriteLine("Equals test:");
        Console.WriteLine(s1.Equals(s2));

        Console.WriteLine("Operator == test:");
        Console.WriteLine(s1 == s2);

        Console.WriteLine("Operator != test:");
        Console.WriteLine(s1 != s3);

        // Testing hashing
        Console.WriteLine("HashCode:");
        Console.WriteLine("Student 1 hash: " + s1.GetHashCode());
        Console.WriteLine("Student 2 hash: " + s2.GetHashCode());
        Console.WriteLine("Student 3 hash: " + s3.GetHashCode());

        Console.ReadKey();
    }
}