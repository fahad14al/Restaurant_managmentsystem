using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace ResturantApp.Controllers.Shared
{
    [ApiController]
    [Route("api/[controller]")]
    [ApiExplorerSettings(IgnoreApi = true)]
    public class ErrorController : ControllerBase
    {
        [Route("/error")]
        public IActionResult HandleError()
        {
            var context = HttpContext.Features.Get<IExceptionHandlerFeature>();
            var exception = context?.Error; // Can log this using a logger

            return StatusCode(500, new
            {
                message = "An unexpected error occurred on the server.",
                detail = exception?.Message
            });
        }

        [Route("/error/{statusCode}")]
        public IActionResult HandleErrorCode(int statusCode)
        {
            string message = statusCode switch
            {
                400 => "Bad Request.",
                401 => "Unauthorized access.",
                403 => "Forbidden access.",
                404 => "Resource not found.",
                _ => "An error occurred."
            };

            return StatusCode(statusCode, new { statusCode = statusCode, message = message });
        }
    }
}
