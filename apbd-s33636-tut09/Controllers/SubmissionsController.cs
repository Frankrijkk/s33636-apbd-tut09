using apbd_s33636_tut09.Dtos;
using apbd_s33636_tut09.Exceptions;
using apbd_s33636_tut09.Services;
using Microsoft.AspNetCore.Http.Extensions;
using Microsoft.AspNetCore.Mvc;

namespace apbd_s33636_tut09.Controllers;



[ApiController]
[Route("/api/[controller]")]
public class SubmissionsController : ControllerBase
{
    private readonly ISubmissionService _submissionService;
    public SubmissionsController(ISubmissionService submissionService)
    {
        _submissionService = submissionService;
    }

    [HttpPost]
    public async Task<IActionResult> AddSubmission([FromBody] CreateSubmissionDto dto)
    {
        try
        {
            SubmissionDto response = await _submissionService.AddSubmission(dto);
            Uri uri = new Uri(Request.GetDisplayUrl() + "/" + response.Id);

            return Created(uri, response);
        }
        catch (NotFoundException e)
        {
            return NotFound(e.Message);
        }
        catch (InvalidUrlException e)
        {
            return BadRequest(e.Message);
        }
        catch(Exception e)
        {
            return BadRequest(e.Message);
        }
    }

    [HttpPut("{id}/grade")]
    public async Task<IActionResult> GradeSubmission(int id, [FromBody] GradeSubmissionDto dto)
    {
        try
        {
            SubmissionDto repsonse = await _submissionService.AddGradeToSubmission(id, dto);
            return Ok(dto);
        }
        catch (NotFoundException e)
        {
            return NotFound(e.Message);
        }
        catch (NotGradedException e)
        {
            return BadRequest(e.Message);
        }
        catch (Exception e)
        {
            return StatusCode(500, e.Message);
        }
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteSubmission(int id)
    {
        try
        {
            await _submissionService.DeleteSubmission(id);
            return NoContent();

        }
        catch (NotGradedException e)
        {
            return BadRequest(e.Message);
        }
        catch (NotFoundException e)
        {
            return NotFound(e.Message);
        }
        catch (Exception e)
        {
            return StatusCode(500, e.Message);
        }
        
    }
    
    [HttpGet("{id}")]
    public async Task<IActionResult> GetSubmission([FromRoute]int id)
    {
        try
        {
            SubmissionDto dto = await _submissionService.GetSubmission(id);
            return Ok(dto);
        }
        catch (NotFoundException e)
        {
            return NotFound(e.Message);
        }catch(Exception e)
        {
            return StatusCode(500, e.Message);
        }
    }
}