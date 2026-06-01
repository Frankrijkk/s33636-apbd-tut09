namespace apbd_s33636_tut09.Dtos;

public class AssignmentDto
{
    public int Id { get; set; }
    public string Title { get; set; } = String.Empty;
    public DateTime DueDate { get; set; }
    public int MaxPoints { get; set; }
    public string PublishedStatus { get; set; } = String.Empty;
    public int SubmissionCount { get; set; } 
    
}