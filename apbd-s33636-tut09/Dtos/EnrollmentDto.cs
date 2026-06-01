using apbd_s33636_tut09.Models;

namespace apbd_s33636_tut09.Dtos;

public class EnrollmentDto
{
    public CourseDto Course { get; set; }= new CourseDto();
    public DateOnly  EnrollmentDate { get; set; }
    public string Status { get; set; } = String.Empty;
    
}