using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RestaurantOrderingSystem.Data;
using RestaurantOrderingSystem.DTOs.Table;
using RestaurantOrderingSystem.Models;
using System.Linq;
using System.Threading.Tasks;

namespace ResturantApp.Controllers.Admin
{
    [Authorize(Roles = "Admin")]
    [ApiController]
    [Route("api/admin/tables")]
    public class TableController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public TableController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/admin/tables
        [HttpGet]
        public async Task<IActionResult> GetTables()
        {
            var tables = await _context.Tables
                .Select(t => new TableDto
                {
                    Id = t.Id,
                    TableNumber = t.TableNumber,
                    QrCodeUrl = t.QrCodeUrl
                })
                .ToListAsync();

            return Ok(tables);
        }

        // GET: api/admin/tables/5
        [HttpGet("{id}")]
        public async Task<IActionResult> GetTable(int id)
        {
            var table = await _context.Tables.FindAsync(id);
            if (table == null)
            {
                return NotFound(new { message = "Table not found." });
            }

            var dto = new TableDto
            {
                Id = table.Id,
                TableNumber = table.TableNumber,
                QrCodeUrl = table.QrCodeUrl
            };

            return Ok(dto);
        }

        // POST: api/admin/tables
        [HttpPost]
        public async Task<IActionResult> CreateTable([FromBody] TableDto dto)
        {
            if (string.IsNullOrEmpty(dto.TableNumber))
            {
                return BadRequest(new { message = "Table number is required." });
            }

            // Verify if table number already exists
            var exists = await _context.Tables.AnyAsync(t => t.TableNumber == dto.TableNumber);
            if (exists)
            {
                return BadRequest(new { message = $"Table with name/number '{dto.TableNumber}' already exists." });
            }

            var table = new Table
            {
                TableNumber = dto.TableNumber,
                QrCodeUrl = "" // Will set below after getting the database identity Id
            };

            _context.Tables.Add(table);
            await _context.SaveChangesAsync();

            // Auto-generate QR code endpoint pointing to this table ID
            table.QrCodeUrl = $"/scan/{table.Id}";
            await _context.SaveChangesAsync();

            var resultDto = new TableDto
            {
                Id = table.Id,
                TableNumber = table.TableNumber,
                QrCodeUrl = table.QrCodeUrl
            };

            return CreatedAtAction(nameof(GetTable), new { id = table.Id }, resultDto);
        }

        // PUT: api/admin/tables/5
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateTable(int id, [FromBody] TableDto dto)
        {
            if (string.IsNullOrEmpty(dto.TableNumber))
            {
                return BadRequest(new { message = "Table number is required." });
            }

            var table = await _context.Tables.FindAsync(id);
            if (table == null)
            {
                return NotFound(new { message = "Table not found." });
            }

            // Verify if table number already exists elsewhere
            var exists = await _context.Tables.AnyAsync(t => t.TableNumber == dto.TableNumber && t.Id != id);
            if (exists)
            {
                return BadRequest(new { message = $"Another table with name/number '{dto.TableNumber}' already exists." });
            }

            table.TableNumber = dto.TableNumber;
            // Update URL to match ID if not matching
            table.QrCodeUrl = $"/scan/{table.Id}";

            await _context.SaveChangesAsync();

            return Ok(new { message = "Table updated successfully.", tableId = table.Id, tableNumber = table.TableNumber });
        }

        // DELETE: api/admin/tables/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTable(int id)
        {
            var table = await _context.Tables.FindAsync(id);
            if (table == null)
            {
                return NotFound(new { message = "Table not found." });
            }

            _context.Tables.Remove(table);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Table deleted successfully." });
        }
    }
}
