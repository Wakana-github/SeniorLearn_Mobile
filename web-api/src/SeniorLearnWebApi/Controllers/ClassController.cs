using Microsoft.AspNetCore.Mvc;
using MongoDB.Bson;
using SeniorLearnWebApi.Services;
using SeniorLearnWebApi.Data.Models;

namespace SeniorLearnWebApi.Controllers;

[ApiController]
[Route("api/classes")]
public class ClassController : ControllerBase
{
    private readonly ClassService _classService;

    public ClassController(ClassService classService)
    {
        _classService = classService;
    }

    // GET: api/classes   
    [HttpGet]
    public async Task<IActionResult> GetClasses()
    {
        // Get all classes
        var classes = await _classService.GetClassesAsync();

        return Ok(classes);
    }

    // GET: api/classes/course/{courseId}      //Get classes in a course by course ID 
    [HttpGet("course/{courseId}")]
    public async Task<IActionResult> GetClassesByCourseId(
        string courseId)
    {
        if (!ObjectId.TryParse(courseId, out var objectId))
        {
            return BadRequest(new
            {
                message = "The Course ID is invalid. Please select a valid Course."
            });
        }

        //Get classes in a course by course ID 
        var classes =
            await _classService.GetClassesByCourseIdAsync(objectId);

        return Ok(classes);
    }

    // GET: api/classes/{id}  Get course by ID
    [HttpGet("{id}")]
    public async Task<IActionResult> GetClass(string id)
    {
        if (!ObjectId.TryParse(id, out var classId))
        {
            return BadRequest(new
            {
                message = "Invalid Class ID"
            });
        }

        //Get class by ID
        var classItem =
            await _classService.GetClassByIdAsync(classId);

        if (classItem == null)
        {
            return NotFound(new
            {
                message = "The selected Class not found."
            });
        }

        return Ok(classItem);
    }

    //Update class information
    // PUT: api/classes/{id}
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateClass(
        string id,
        [FromBody] Class updatedClass)
    {
        if (!ObjectId.TryParse(id, out var classId))
        {
            return BadRequest(new
            {
                message = "The Class ID is invalid."
            });
        }

        try
        {
            var classItem = await _classService.UpdateClassAsync(
                classId,
                updatedClass);

            if (classItem == null)
            {
                return NotFound(new
                {
                    message = "The selected Class not found."
                });
            }

            return Ok(classItem);
        }
        catch (ArgumentException)
        {
            return BadRequest(new
            {
                message = "The Class information is invalid."
            });
        }
    }


    // DELETE: api/classes/{id}
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteClass(string id)
    {
        if (!ObjectId.TryParse(id, out var classId))
        {
            return BadRequest(new
            {
                message = "The Class ID is invalid."
            });
        }

        var deleted = await _classService.DeleteClassAsync(classId);

        if (!deleted)
        {
            return NotFound(new
            {
                message = "The selected Class could not be found."
            });
        }

        return Ok(new
        {
            message = "The Class has been deleted successfully."
        });
    }
}