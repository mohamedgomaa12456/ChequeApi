using ChequeApi.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ChequeApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    //[Authorize(Roles = "Admin1,Admin2")]
    public class BeneficiariesController : ControllerBase
    {
        private readonly ChequeDbContext _context;
        public BeneficiariesController(ChequeDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Beneficiary>>> GetAll()
        {
            return await _context.Beneficiaries.ToListAsync();
        }

        [HttpPost]
        public async Task<IActionResult> Add(Beneficiary model)
        {
            _context.Beneficiaries.Add(model);
            await _context.SaveChangesAsync();
            return Ok(model);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var item = await _context.Beneficiaries.FindAsync(id);
            if (item == null) return NotFound();

            _context.Beneficiaries.Remove(item);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
