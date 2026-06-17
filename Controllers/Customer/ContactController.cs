using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace ResturantApp.Controllers.Customer
{
    [ApiController]
    [Route("api/contact")]
    public class ContactController : ControllerBase
    {
        // GET: api/contact
        [HttpGet]
        public IActionResult GetContactInfo()
        {
            return Ok(new
            {
                restaurantName = "The Gourmet Pavilion",
                address = "123 Culinary Boulevard, Food Haven",
                phone = "+1 (555) 019-2834",
                email = "contact@gourmetpavilion.com",
                openingHours = new
                {
                    weekdays = "10:00 AM - 10:00 PM",
                    weekends = "09:00 AM - 11:30 PM"
                },
                socials = new
                {
                    facebook = "https://facebook.com/gourmetpavilion",
                    instagram = "https://instagram.com/gourmetpavilion"
                }
            });
        }

        // POST: api/contact/submit
        [HttpPost("submit")]
        public IActionResult SubmitContactMessage([FromBody] ContactMessageDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            // In a production system, this would be saved to a database table or emailed.
            // Since there is no database model for contact messages, we return success.
            return Ok(new
            {
                message = "Thank you for reaching out! We have received your message and will respond shortly.",
                name = dto.Name
            });
        }
    }

    public class ContactMessageDto
    {
        [Required]
        public string Name { get; set; }

        [Required, EmailAddress]
        public string Email { get; set; }

        [Required]
        public string Message { get; set; }
    }
}
