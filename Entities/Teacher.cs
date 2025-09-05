namespace EF_5.Entities;
public class Teacher
{
    public int TeacherId { get; set; }
    public string FullName { get; set; }
    public string Subject { get; set; }
    public string Email { get; set; }
    public int YearsOfExperience { get; set; }
    public ICollection<Student> Students { get; set; }
}
