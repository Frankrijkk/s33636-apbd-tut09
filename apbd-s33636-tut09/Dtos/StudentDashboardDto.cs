namespace apbd_s33636_tut09.Dtos;

public class StudentDashboardDto
{
    public int StudentId { get; set; }
    public string IndexNumber { get; set; } = String.Empty;
    public string FullName { get; set; } = String.Empty;
    public string ActiveStatus { get; set; } = String.Empty;
    public HashSet<EnrollmentDto> Enrollments { get; set; } = new HashSet<EnrollmentDto>();
    public HashSet<SubmissionDto> Submissions { get; set; } = new HashSet<SubmissionDto>();

}