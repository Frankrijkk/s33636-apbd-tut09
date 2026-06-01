namespace apbd_s33636_tut09.Dtos;

public class SubmissionDto
{
    public int Id { get; set; }
    public StudentDashboardDto? Student { get; set; } 
    public AssignmentDto? Assignment { get; set; } 
    public string RepositoryUrl { get; set; } = String.Empty;
    public string Status { get; set;  } =  String.Empty;
    public int? Score { get; set; }
    public string? Feedback { get; set; } = String.Empty;
}