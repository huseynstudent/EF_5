namespace EF_5.Entities;

public class Person
{
    public int PersonId { get; set; }
    public string FullName { get; set; }
    public DateTime BirthDate { get; set; }
    public string Email { get; set; }
    public string? PhoneNumber { get; set; }
    public Passport Passport { get; set; }
}
