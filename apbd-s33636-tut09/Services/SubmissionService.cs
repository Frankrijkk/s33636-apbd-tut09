using apbd_s33636_tut09.Data;
using apbd_s33636_tut09.Dtos;
using apbd_s33636_tut09.Exceptions;
using apbd_s33636_tut09.Models;
using Microsoft.EntityFrameworkCore;

namespace apbd_s33636_tut09.Services;

public class SubmissionService : ISubmissionService
{
    private UniversityTasksDbContext _context;

    public SubmissionService(UniversityTasksDbContext context)
    {
        _context = context;
    }

    public async Task<List<CourseDto>> GetCourses(bool? activeOnly)
    {
        var courses = await _context.Courses.Where(c => c.IsActive == activeOnly || !activeOnly.HasValue || !activeOnly.Value)
            .Include(c => c.Assignments).AsNoTracking().ToListAsync();

        List<CourseDto> courseDtos = new List<CourseDto>();
        foreach (var c in courses)
        {
            CourseDto courseDto = new CourseDto();
            courseDto.CourseId = c.CourseId;
            courseDto.Name = c.Name;
            courseDto.CourseCode = c.Code;
            courseDto.Credits = c.Credits;
            courseDto.AssignmentsCount = c.Assignments.Count;
            courseDtos.Add(courseDto);
        }

        return courseDtos;
    }

    public async Task<List<AssignmentDto>> GetAssignmentsOfCourse(int courseId, bool? publishedOnly)
    {
        var assignments = await _context.Assignments.Where(a => a.CourseId == courseId)
            .Where(a => a.IsPublished == publishedOnly || !publishedOnly.HasValue || !publishedOnly.Value)
            .Include(a => a.Submissions).AsNoTracking().ToListAsync();

        
        List<AssignmentDto> result = new List<AssignmentDto>();
        foreach (var a in assignments)
        {
            AssignmentDto dto = new AssignmentDto();
            dto.Id = a.AssignmentId;
            dto.DueDate = a.DueDate;
            dto.MaxPoints = a.MaxPoints;
            dto.PublishedStatus = a.IsPublished ? "Published" : "Private";
            dto.SubmissionCount = a.Submissions.Count;
            dto.Title = a.Title;
            result.Add(dto);
        }

        return result;
    }

    public async Task<StudentDashboardDto> GetStudentDashboard(int id)
    {
        var student = await _context.Students.Include(s => s.Submissions).ThenInclude(s => s.Assignment)
            .Include(s => s.Enrollments).ThenInclude(e => e.Course).AsNoTracking().FirstOrDefaultAsync(s => s.StudentId == id);
        if (student == null)
        {
            throw new NotFoundException("Student not found");
        }

        StudentDashboardDto studentDashboardDto = new StudentDashboardDto();
        studentDashboardDto.StudentId = student.StudentId;
        studentDashboardDto.FullName = student.FullName;
        studentDashboardDto.ActiveStatus = student.IsActive ? "Active" : "Inactive";
        studentDashboardDto.IndexNumber = student.IndexNumber;

        foreach (var s in student.Submissions)
        {
            SubmissionDto dto = new SubmissionDto();
            dto.Id = s.SubmissionId;
            dto.Feedback = s.Feedback;
            dto.RepositoryUrl = s.RepositoryUrl;
            dto.Score = s.Score;
            dto.Status = s.Status;
            dto.Assignment = new AssignmentDto();
            dto.Assignment.Id = s.Assignment.AssignmentId;
            dto.Assignment.Title = s.Assignment.Title;
            dto.Assignment.MaxPoints = s.Assignment.MaxPoints;
            dto.Assignment.DueDate = s.Assignment.DueDate;
            studentDashboardDto.Submissions.Add(dto);
        }

        foreach (var e in student.Enrollments)
        {
            EnrollmentDto dto = new EnrollmentDto();
            dto.Status = e.Status;
            dto.EnrollmentDate = e.EnrolledAt;
            dto.Course.CourseCode = e.Course.Code;
            dto.Course.CourseId = e.Course.CourseId;
            dto.Course.Credits = e.Course.Credits;
            dto.Course.Name = e.Course.Name;
            studentDashboardDto.Enrollments.Add(dto);
        }

        return studentDashboardDto;
    }

    public async Task<SubmissionDto> GetSubmission(int id)
    {
        SubmissionDto submissionDto = new SubmissionDto();
        var s = await _context.Submissions.Include(s=>s.Student).Include(s=>s.Assignment).AsNoTracking().FirstOrDefaultAsync(s => s.SubmissionId == id);
        if (s == null)
        {
            throw new NotFoundException("Submission not found");
        }
        submissionDto.Id = s.SubmissionId;
        submissionDto.Feedback = s.Feedback;
        submissionDto.RepositoryUrl = s.RepositoryUrl;
        submissionDto.Score = s.Score;
        submissionDto.Status = s.Status;
        submissionDto.Student = new StudentDashboardDto();
        submissionDto.Student.StudentId = s.Student.StudentId;
        submissionDto.Student.IndexNumber = s.Student.IndexNumber;
        submissionDto.Student.FullName = s.Student.FullName;
        submissionDto.Student.ActiveStatus = s.Student.IsActive ? "Active" : "Inactive";
        submissionDto.Assignment = new AssignmentDto();
        submissionDto.Assignment.Id = s.AssignmentId;
        submissionDto.Assignment.Title = s.Assignment.Title;
        submissionDto.Assignment.MaxPoints = s.Assignment.MaxPoints;
        submissionDto.Assignment.DueDate = s.Assignment.DueDate;
        return submissionDto;
    }

    public async Task<SubmissionDto> AddSubmission(CreateSubmissionDto createSubmissionDto)
    {
        DateTime now  = DateTime.Now;
        if (createSubmissionDto.RepositoryUrl == null || createSubmissionDto.RepositoryUrl == "" ||
            !createSubmissionDto.RepositoryUrl.StartsWith("https://"))
        {
            throw new InvalidUrlException("Invalid repository url");
        }

        var studentAndAssignment = await _context.Students.Where(s => s.StudentId == createSubmissionDto.StudentId && s.IsActive).Where(student => student.Submissions.All(s => s.AssignmentId != createSubmissionDto.AssignmentId))
            .Join(_context.Enrollments,
                s => s.StudentId,
                e => e.StudentId,
                (s, e) => new { s, e }).Where(pair => pair.e.Status == "Active" || pair.e.Status == "Completed")
            .Join(_context.Assignments,
                pair => pair.e.CourseId,
                a => a.CourseId,
                (pair, a) => new { pair.s, pair.e, a })
            .Where(triple => triple.a.AssignmentId == createSubmissionDto.AssignmentId && triple.a.IsPublished).Select(triple =>new {triple.s,triple.a} ).FirstOrDefaultAsync();
        if (studentAndAssignment == null)
        {
            throw new NotFoundException("Student or Assignment not found");
        }

        Submission submission = new Submission();
        submission.StudentId = createSubmissionDto.StudentId;
        submission.AssignmentId = createSubmissionDto.AssignmentId;
        
        submission.Status = studentAndAssignment.a.IsOverdue(now) ? "Late" : "Submitted";
        submission.SubmittedAt =   now ;
        submission.RepositoryUrl = createSubmissionDto.RepositoryUrl;
        
        var sub  = _context.Submissions.Add(submission);
        await _context.SaveChangesAsync();
        SubmissionDto subDto = new SubmissionDto();
        subDto.Id = sub.Entity.SubmissionId;

        subDto.Status = sub.Entity.Status;
        subDto.RepositoryUrl = sub.Entity.RepositoryUrl;
        return subDto;


    }

    
    public async Task<SubmissionDto> AddGradeToSubmission(int submissionId, GradeSubmissionDto gradeSubmissionDto)
    {
        if (gradeSubmissionDto.Score < 0)
        {
            throw new NotGradedException("Score must be greater than 0");
        }
        
        Submission? submission = await _context.Submissions.Where(sub => sub.SubmissionId == submissionId).Include(s=>s.Assignment).FirstOrDefaultAsync();
        if (submission == null)
        {
            throw new NotFoundException("Submission not found");
        }

        if (gradeSubmissionDto.Score > submission.Assignment.MaxPoints)
        {
            throw new NotGradedException("Score must be less than or equal to max points");
        }
        submission.Score = gradeSubmissionDto.Score;
        submission.Status = "Graded";
        submission.Feedback = gradeSubmissionDto.Feedback;
        await _context.SaveChangesAsync();
        SubmissionDto subDto = new SubmissionDto();
        subDto.Id = submission.SubmissionId;
        subDto.Status = submission.Status;
        subDto.RepositoryUrl = submission.RepositoryUrl;
        subDto.Score = submission.Score;
        subDto.Feedback = submission.Feedback;
        return subDto;
    }

    public async Task DeleteSubmission(int id)
    {
        Submission? submission = await _context.Submissions.Where(s => s.SubmissionId == id )
            .FirstOrDefaultAsync();
        if (submission == null)
        {
            throw new NotFoundException("Submission not found");
        }

        if (submission.Status == "Graded")
        {
            throw new NotGradedException("Submission is already graded");
        }
        _context.Submissions.Remove(submission);
        await _context.SaveChangesAsync();
    }
}