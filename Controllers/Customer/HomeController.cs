using Microsoft.AspNetCore.Mvc;

namespace ResturantApp.Controllers.Customer
{
    [ApiController]
    [Route("api/info")]
    public class ApiInfoController : ControllerBase
    {
        [HttpGet]
        public IActionResult Index()
        {
            return Ok(new
            {
                appName = "Restaurant Ordering & Management System API",
                version = "1.0.0",
                status = "Online",
                endpoints = new[]
                {
                    "/api/session/start?tableId={id} (Scan QR)",
                    "/api/menu/categories (Get Categories)",
                    "/api/menu/items (Get Menu)",
                    "/api/cart (Manage Cart)",
                    "/api/order (Place / Track Orders)",
                    "/api/account/login (Staff Login)"
                }
            });
        }
    }
}
