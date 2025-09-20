using Azure.Messaging.ServiceBus;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using System.Text.Json;

using ELearning.Infrastructure.Services;
using OrderModel = ELearning.Models.Order;
using EnrollmentModel = ELearning.Models.Enrollment;
using CourseModel = ELearning.Models.Course;
using Order.API.Models;

namespace Order.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class OrderController : ControllerBase
    {
        private readonly ICosmosDbService _cosmosDbService;
        private readonly ServiceBusClient? _serviceBusClient;

        public OrderController(ICosmosDbService cosmosDbService, ServiceBusClient? serviceBusClient = null)
        {
            _cosmosDbService = cosmosDbService;
            _serviceBusClient = serviceBusClient;
        }

        [HttpPost("create")]
        public async Task<IActionResult> CreateOrder([FromBody] CreateOrderRequest request)
        {
            try
            {
                var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

                if (string.IsNullOrEmpty(userId))
                {
                    return Unauthorized(new { message = "Invalid token" });
                }

                // Validate course exists
                var course = await _cosmosDbService.GetItemAsync<CourseModel>(
                    request.CourseId,
                    request.CourseId,
                    "Courses");

                if (course == null || !course.IsActive)
                {
                    return BadRequest(new { message = "Course not found or not available" });
                }

                // Check if already enrolled
                var existingEnrollments = await _cosmosDbService.GetItemsAsync<EnrollmentModel>(
                    $"SELECT * FROM c WHERE c.userId = '{userId}' AND c.courseId = '{request.CourseId}' AND c.status = 'Active'",
                    "Enrollments");

                if (existingEnrollments.Any())
                {
                    return BadRequest(new { message = "Already enrolled in this course" });
                }

                // Create order
                var order = new OrderModel
                {
                    Id = Guid.NewGuid().ToString(),
                    UserId = userId,
                    CourseId = request.CourseId,
                    Amount = course.Price,
                    Status = "Pending",
                    OrderDate = DateTime.UtcNow
                };

                await _cosmosDbService.AddItemAsync(
                    order,
                    order.UserId,
                    "Orders");

                // Process order (simulate payment)
                await ProcessOrder(order);

                return Ok(new { orderId = order.Id, message = "Order created successfully" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Internal server error", details = ex.Message });
            }
        }

        [HttpGet("history")]
        public async Task<IActionResult> GetOrderHistory()
        {
            try
            {
                var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

                if (string.IsNullOrEmpty(userId))
                {
                    return Unauthorized(new { message = "Invalid token" });
                }

                var orders = await _cosmosDbService.GetItemsAsync<OrderModel>(
                    $"SELECT * FROM c WHERE c.userId = '{userId}' ORDER BY c.orderDate DESC",
                    "Orders");

                var orderHistory = new List<object>();

                foreach (var order in orders)
                {
                    var course = await _cosmosDbService.GetItemAsync<CourseModel>(
                        order.CourseId,
                        order.CourseId,
                        "Courses");

                    if (course != null)
                    {
                        orderHistory.Add(new
                        {
                            orderId = order.Id,
                            courseId = course.Id,
                            courseTitle = course.Title,
                            amount = order.Amount,
                            orderDate = order.OrderDate,
                            status = order.Status
                        });
                    }
                }

                return Ok(orderHistory);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Internal server error", details = ex.Message });
            }
        }

        private async Task ProcessOrder(OrderModel order)
        {
            try
            {
                // Simulate payment processing
                await Task.Delay(1000);

                // Create enrollment
                var enrollment = new EnrollmentModel
                {
                    Id = Guid.NewGuid().ToString(),
                    UserId = order.UserId,
                    CourseId = order.CourseId,
                    Status = "Active",
                    EnrolledAt = DateTime.UtcNow
                };

                await _cosmosDbService.AddItemAsync(
                    enrollment,
                    enrollment.UserId,
                    "Enrollments");

                // Update order status
                order.Status = "Completed";
                await _cosmosDbService.UpdateItemAsync(
                    order.Id,
                    order,
                    "Orders",
                    order.UserId);

                // Send message to notify other services (if Service Bus is available)
                if (_serviceBusClient != null)
                {
                    try
                    {
                        var sender = _serviceBusClient.CreateSender("enrollment-queue");
                        var message = new ServiceBusMessage(JsonSerializer.Serialize(enrollment));
                        await sender.SendMessageAsync(message);
                    }
                    catch (Exception ex)
                    {
                        // Log error but don't fail the order
                        Console.WriteLine($"Failed to send Service Bus message: {ex.Message}");
                    }
                }
            }
            catch (Exception)
            {
                order.Status = "Failed";
                await _cosmosDbService.UpdateItemAsync(
                    order.Id,
                    order,
                    "Orders",
                    order.UserId);
                throw;
            }
        }
    }
}
