using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RestaurantOrderingSystem.Data;
using System.Threading.Tasks;

namespace ResturantApp.Controllers.QR
{
    [ApiController]
    [Route("api/qr/tables")]
    public class TableController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public TableController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/qr/tables/5
        [HttpGet("{id}")]
        public async Task<IActionResult> GetTableInfo(int id)
        {
            var table = await _context.Tables
                .Select(t => new
                {
                    t.Id,
                    t.TableNumber
                })
                .FirstOrDefaultAsync(t => t.Id == id);

            if (table == null)
            {
                return NotFound(new { message = "Table not found." });
            }

            return Ok(table);
        }
    }
}
