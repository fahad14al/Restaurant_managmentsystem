using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;

namespace ResturantApp.Controllers.Admin
{
    [Authorize(Roles = "Admin")]
    [ApiController]
    [Route("api/admin/contact-messages")]
    public class ContactController : ControllerBase
    {
        // GET: api/admin/contact-messages
        [HttpGet]
        public IActionResult GetSubmittedMessages()
        {
            // Since contact messages are not stored in the DB in this version,
            // we return a seed list of mock messages for demonstration purposes.
            var mockMessages = new List<object>
            {
                new { Id = 1, Name = "Alice Smith", Email = "alice@example.com", Message = "Great food! The steak was cooked perfectly. Table service was fast.", SubmittedAt = DateTime.Now.AddDays(-2) },
                new { Id = 2, Name = "Bob Jones", Email = "bob@example.com", Message = "Could you please add more vegan options to the menu?", SubmittedAt = DateTime.Now.AddDays(-1) },
                new { Id = 3, Name = "Charlie Brown", Email = "charlie@example.com", Message = "Loved the QR code ordering system! So easy to use.", SubmittedAt = DateTime.Now.AddMinutes(-45) }
            };

            return Ok(mockMessages);
        }
    }
}
