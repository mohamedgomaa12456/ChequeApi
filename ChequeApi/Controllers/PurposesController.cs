using ChequeApi.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ChequeApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    //[Authorize(Roles = "Admin1,Admin2")]
    public class PurposesController : ControllerBase
    {
        private readonly ChequeDbContext _context;
        public PurposesController(ChequeDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Purpose>>> GetAll()
        {
            return await _context.Purposes.ToListAsync();
        }

        [HttpPost]
        public async Task<IActionResult> Add(Purpose model)
        {
            _context.Purposes.Add(model);
            await _context.SaveChangesAsync();
            return Ok(model);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var item = await _context.Purposes.FindAsync(id);
            if (item == null) return NotFound();

            _context.Purposes.Remove(item);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
