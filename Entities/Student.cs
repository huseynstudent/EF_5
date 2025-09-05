namespace EF_5.Entities;

public class Student
{
    public int StudentId { get; set; }
    public string FullName { get; set; }
    public int GradeLevel { get; set; }
    public string Email { get; set; }
    public DateTime EnrollmentDate { get; set; }
    public int TeacherId { get; set; }
    public Teacher Teacher { get; set; }
}
