namespace apbd_s33636_tut09.Dtos;

public class CourseDto
{
    public int CourseId { get; set; }
    public string CourseCode { get; set; } = String.Empty;
    public string Name { get; set; } = String.Empty;
    public int Credits { get; set; } 
    public int? AssignmentsCount { get; set; }
}