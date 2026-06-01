namespace apbd_s33636_tut09.Dtos;

public class CreateSubmissionDto
{
    public int AssignmentId { get; set; }
    public int StudentId { get; set; }
    public string RepositoryUrl { get; set; } = String.Empty;
    
}