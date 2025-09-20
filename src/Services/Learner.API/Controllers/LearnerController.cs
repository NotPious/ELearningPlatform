using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ELearning.Infrastructure.Services;
using ELearning.Models;

namespace Learner.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class LearnerController : ControllerBase
    {
        private readonly ICosmosDbService _cosmosDbService;

        public LearnerController(ICosmosDbService cosmosDbService)
        {
            _cosmosDbService = cosmosDbService;
        }

        [HttpGet("enrollments")]
        public async Task<IActionResult> GetEnrollments()
        {
            try
            {
                var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                
                if (string.IsNullOrEmpty(userId))
                {
                    return Unauthorized(new { message = "Invalid token" });
                }

                var enrollments = await _cosmosDbService.GetItemsAsync<Enrollment>(
                    $"SELECT * FROM c WHERE c.userId = '{userId}' AND c.status = 'Active'", 
                    "Enrollments");

                var enrollmentDetails = new List<object>();

                foreach (var enrollment in enrollments)
                {
                    var course = await _cosmosDbService.GetItemAsync<Course>(
                        enrollment.CourseId, 
                        enrollment.CourseId, 
                        "Courses");

                    if (course != null)
                    {
                        enrollmentDetails.Add(new
                        {
                            enrollmentId = enrollment.Id,
                            courseId = course.Id,
                            title = course.Title,
                            description = course.Description,
                            instructor = course.Instructor,
                            durationHours = course.DurationHours,
                            enrolledAt = enrollment.EnrolledAt,
                            status = enrollment.Status
                        });
                    }
                }

                return Ok(enrollmentDetails);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Internal server error", details = ex.Message });
            }
        }

        [HttpGet("courses/available")]
        public async Task<IActionResult> GetAvailableCourses()
        {
            try
            {
                var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

                if (string.IsNullOrEmpty(userId))
                {
                    return Unauthorized(new { message = "Invalid token" });
                }

                // Get all active courses
                var allCourses = await _cosmosDbService.GetItemsAsync<Course>(
                    "SELECT * FROM c WHERE c.isActive = true", 
                    "Courses");

                // Get user's enrollments
                var userEnrollments = await _cosmosDbService.GetItemsAsync<Enrollment>(
                    $"SELECT * FROM c WHERE c.userId = '{userId}' AND c.status = 'Active'", 
                    "Enrollments");

                var enrolledCourseIds = userEnrollments.Select(e => e.CourseId).ToHashSet();

                // Filter out enrolled courses
                var availableCourses = allCourses.Where(c => !enrolledCourseIds.Contains(c.Id));

                return Ok(availableCourses);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Internal server error", details = ex.Message });
            }
        }

        [HttpGet("courses/{courseId}")]
        public async Task<IActionResult> GetCourseDetails(string courseId)
        {
            try
            {
                var course = await _cosmosDbService.GetItemAsync<Course>(
                    courseId, 
                    courseId, 
                    "Courses");

                if (course == null || !course.IsActive)
                {
                    return NotFound(new { message = "Course not found" });
                }

                return Ok(course);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Internal server error", details = ex.Message });
            }
        }
    }
}
