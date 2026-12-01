using Microsoft.AspNetCore.Mvc;
using MongoDB.Bson;
using SeniorLearnWebApi.Data.Models;
using SeniorLearnWebApi.Services;

namespace SeniorLearnWebApi.Controllers;

[ApiController]
[Route("api/courses")]
public class CourseController : ControllerBase
{
    private readonly CourseService _courseService;

    public CourseController(CourseService courseService)
    {
        _courseService = courseService;
    }

    // POST: api/courses
    [HttpPost]
    public async Task<IActionResult> CreateCourse(
        [FromBody] Course course)
    {
        try
        {
            var createdCourse =
                await _courseService.CreateCourseAsync(course);

            return Ok(createdCourse);
        }
        catch (ArgumentException)
        {
            return BadRequest(new { message = "Invalid data."});
        }
    }

    // GET: api/courses
    [HttpGet]
    public async Task<IActionResult> GetCourses()
    {
        var courses = await _courseService.GetCoursesAsync();

        return Ok(courses);
    }

    // GET: api/courses/{id}
    [HttpGet("{id}")]
    public async Task<IActionResult> GetCourse(string id)
    {
        if (!ObjectId.TryParse(id, out var courseId))
        {
            return BadRequest(new { message = "Invalid Course ID." });
        }

        var course =
            await _courseService.GetCourseByIdAsync(courseId);

        if (course == null)
        {
            return NotFound(new { message = "Course not found." });
        }

        return Ok(course);
    }

    // PUT: api/courses/{id}
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateCourse(
        string id,
        [FromBody] Course updatedCourse)
    {
        if (!ObjectId.TryParse(id, out var courseId))
        {
            return BadRequest(new
            {
                message = "The Course ID is invalid."
            });
        }

        try
        {
            var course = await _courseService.UpdateCourseAsync(
                courseId,
                updatedCourse);

            if (course == null)
            {
                return NotFound(new
                {
                    message = "The selected Course not found."
                });
            }

            return Ok(course);
        }
        catch (ArgumentException)
        {
            return BadRequest(new
            {
                message = "The Course information is invalid."
            });
        }
    }

// DELETE: api/courses/{id}
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteCourse(string id)
    {
        if (!ObjectId.TryParse(id, out var courseId))
        {
            return BadRequest(new
            {
                message = "The Course ID is invalid."
            });
        }
        //Delete the course
        var deleted = await _courseService.DeleteCourseAsync(courseId);

        if (!deleted)
        {
            return NotFound(new
            {
                message = "The selected Course not found."
            });
        }

        //Delete success
        return Ok(new
        {
            message = "The Course and its Classes have been deleted successfully."
        });
    }

    //Generate classes from the course information
    // POST: api/courses/{id}/generateClasses
    [HttpPost("{id}/generateClasses")]
    public async Task<IActionResult> GenerateClasses(string id)
    {
        if (!ObjectId.TryParse(id, out var courseId))
        {
            return BadRequest(new { message = "Invalid Course ID." });
        }

        try
        {
            var classes =
                await _courseService.GenerateClassesAsync(courseId);

            return Ok(classes);
        }
        catch (KeyNotFoundException)
        {
            return NotFound(new { message = "Course not found. Please select a course from the Course list." });
        }
        catch (InvalidOperationException)
        {
            return Conflict(new { message = "Classes have already been generated." });
        }
        catch (ArgumentException)
        {
            return BadRequest(new { message = "Invalid request. Please check the setting." });
        }
    }
}