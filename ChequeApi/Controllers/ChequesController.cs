using ChequeApi.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Reporting.NETCore;
using System.Data;
using System.IO;

namespace ChequeApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]

    public class ChequesController : ControllerBase
    {
        private readonly ChequeDbContext _context;

        public ChequesController(ChequeDbContext context)
        {
            _context = context;
        }

        // ✅ GET: api/Cheques  (Admin1 & Admin2 فقط)
        [Authorize(Roles = "Admin1,Admin2")]
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Cheque>>> GetCheques()
        {
            return await _context.Cheques.ToListAsync();
        }

        // ✅ GET: api/Cheques/5  (Admin1 & Admin2 فقط)
        [Authorize(Roles = "Admin3,Admin2")]
        [HttpGet("{id}")]
        public async Task<ActionResult<Cheque>> GetCheque(int id)
        {
            var cheque = await _context.Cheques.FindAsync(id);

            if (cheque == null)
            {
                return NotFound();
            }

            return cheque;
        }

        // ✅ PUT: api/Cheques/5  (Admin1 & Admin2 فقط)
        [Authorize(Roles = "Admin1,Admin2")]
        [HttpPut("{id}")]
        public async Task<IActionResult> PutCheque(int id, Cheque cheque)
        {
            if (id != cheque.Id)
            {
                return BadRequest();
            }

            _context.Entry(cheque).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!ChequeExists(id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return NoContent();
        }

        // ✅ POST: api/Cheques  (Admin1, Admin2, User1, User2)
        [Authorize(Roles = "Admin1,Admin2,User1,User2")]
        [HttpPost]
        public async Task<IActionResult> PostCheque(Cheque cheque)
        {
            // ✅ احصل على اسم المستخدم من التوكن
            var userName = User.Identity?.Name;
            cheque.UserName = userName; // نحفظه في قاعدة البيانات

            _context.Cheques.Add(cheque);
            await _context.SaveChangesAsync();

            int chequeId = cheque.Id;

            string bankTybe = cheque.BankType;
            string reportPath = "";
            if (bankTybe == "البنك الاهلي المصري")
            {
                reportPath = Path.Combine(Directory.GetCurrentDirectory(), "Reports", "Ahly_report.rdl");
            }
            else if (bankTybe == "التجاري وفا بنك")
            {
                reportPath = Path.Combine(Directory.GetCurrentDirectory(), "Reports", "Wafa_report.rdl");
            }
            else
                return BadRequest("نوع البنك غير مدعوم");

            LocalReport report = new LocalReport();
            report.ReportPath = reportPath;

            DataTable dt = new DataTable();
            string connectionString = "Server=.;Database=ChequeDB;Trusted_Connection=True;TrustServerCertificate=True;";

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("SELECT * FROM Cheques WHERE Id = @id", con);
                cmd.Parameters.AddWithValue("@id", chequeId);

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
            }

            report.DataSources.Add(new ReportDataSource("DataSet1", dt));
            report.SetParameters(new[] { new ReportParameter("id", chequeId.ToString()) });

            byte[] pdfBytes = report.Render("PDF");

            return File(pdfBytes, "application/pdf", $"Cheque_{cheque.PayeeName}.pdf");
        }


        // ✅ DELETE: api/Cheques/5  (Admin2 فقط)
        [Authorize(Roles = "Admin2")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCheque(int id)
        {
            var cheque = await _context.Cheques.FindAsync(id);
            if (cheque == null)
            {
                return NotFound();
            }

            _context.Cheques.Remove(cheque);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool ChequeExists(int id)
        {
            return _context.Cheques.Any(e => e.Id == id);
        }
    }
}
