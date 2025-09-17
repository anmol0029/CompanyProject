namespace Company.Domain.Entities;

public class Blog
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } 
    
    public int EmployeeId { get; set; }
    public Employee? Employee { get; set; }
}

