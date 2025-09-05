namespace EF_5.Entities;

public class Passport
{
    public int PassportId { get; set; }
    public string PassportNumber { get; set; }
    public string CountryOfIssue { get; set; }
    public DateTime IssueDate { get; set; }
    public DateTime ExpiryDate { get; set; }
    public int PersonId { get; set; }
    public Person Person { get; set; }
}