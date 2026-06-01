using apbd_s33636_tut09.Dtos;
using apbd_s33636_tut09.Exceptions;
using apbd_s33636_tut09.Models;
using apbd_s33636_tut09.Services;
using Microsoft.AspNetCore.Mvc;

namespace apbd_s33636_tut09.Controllers;



[ApiController]
[Route("/api/[controller]")]
public class CourseController : ControllerBase
{
    private readonly ISubmissionService _submissionService;
    public CourseController(ISubmissionService submissionService)
    {
        _submissionService = submissionService;
    }

    [HttpGet]
    public  async Task<IActionResult> GetCourses([FromQuery] bool? activeOnly)
    {
        try
        {
            List<CourseDto> courses =  await _submissionService.GetCourses(activeOnly);
            return Ok(courses);
        }catch(Exception ex)
        {
            return StatusCode(500, ex.Message);
        }
    }

    [HttpGet("{courseId}/assignments")]
    public async Task<IActionResult> GetCourseAssignments([FromRoute] int courseId, [FromQuery] bool publishedOnly)
    {
        try
        {
            List<AssignmentDto> assignments = await _submissionService.GetAssignmentsOfCourse(courseId, publishedOnly);
            return Ok(assignments);

        }
        catch (NotFoundException e)
        {
            return StatusCode(404, e.Message);
        }
        catch (Exception e)
        {
            return StatusCode(500, e.Message);
        }
    }

}