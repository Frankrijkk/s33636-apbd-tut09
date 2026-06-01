using apbd_s33636_tut09.Dtos;
using apbd_s33636_tut09.Exceptions;
using apbd_s33636_tut09.Services;
using Microsoft.AspNetCore.Mvc;

namespace apbd_s33636_tut09.Controllers;


[ApiController]
[Route("/api/[controller]")]
public class StudentController : ControllerBase
{
    private readonly ISubmissionService _submissionService;
    public StudentController(ISubmissionService submissionService)
    {
        _submissionService = submissionService;
    }
    
    [HttpGet("students/{idStudent}/dashboard")]
    public async Task<IActionResult> GetStudentDashboard([FromRoute] int idStudent)
    {
        try
        {
            StudentDashboardDto studentDashboardDto = await _submissionService.GetStudentDashboard(idStudent);
            return Ok(studentDashboardDto);
        }catch(NotFoundException e)
        {
            return StatusCode(404, e.Message);
        }catch(Exception e)
        {
            return StatusCode(500, e.Message);
        }
    }
    
}