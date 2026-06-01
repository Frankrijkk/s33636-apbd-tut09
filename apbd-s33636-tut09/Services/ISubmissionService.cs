using apbd_s33636_tut09.Dtos;

namespace apbd_s33636_tut09.Services;

public interface ISubmissionService
{
     Task<List<CourseDto>> GetCourses(bool? activeOnly);
     Task<List<AssignmentDto>> GetAssignmentsOfCourse(int courseId,bool? publishedOnly);
     
     Task<StudentDashboardDto> GetStudentDashboard(int id);
     
     Task<SubmissionDto> GetSubmission(int id);
     Task<SubmissionDto> AddSubmission(CreateSubmissionDto createSubmissionDto);
     
     Task<SubmissionDto> AddGradeToSubmission(int submissionId, GradeSubmissionDto gradeSubmissionDto );
     
     Task DeleteSubmission(int id);
}