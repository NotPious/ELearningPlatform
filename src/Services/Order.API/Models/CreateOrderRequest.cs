using System.ComponentModel.DataAnnotations;

namespace Order.API.Models
{
    public class CreateOrderRequest
    {
        [Required]
        public string CourseId { get; set; } = string.Empty;
    }
}
