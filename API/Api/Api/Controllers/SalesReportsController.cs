using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Api.Models;

namespace Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SalesReportsController : ControllerBase
    {
        private readonly TehnicalShopContext _context;

        public SalesReportsController(TehnicalShopContext context)
        {
            _context = context;
        }

        // GET: api/SalesReports
        [HttpGet]
        public async Task<ActionResult<IEnumerable<SalesReport>>> GetSalesReports()
        {
            return await _context.SalesReports.ToListAsync();
        }

        // GET: api/SalesReports/5
        [HttpGet("{id}")]
        public async Task<ActionResult<SalesReport>> GetSalesReport(int id)
        {
            var salesReport = await _context.SalesReports.FindAsync(id);

            if (salesReport == null)
            {
                return NotFound();
            }

            return salesReport;
        }

        // PUT: api/SalesReports/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutSalesReport(int id, SalesReport salesReport)
        {
            if (id != salesReport.IdReport)
            {
                return BadRequest();
            }

            _context.Entry(salesReport).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!SalesReportExists(id))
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

        // POST: api/SalesReports
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<SalesReport>> PostSalesReport(SalesReport salesReport)
        {
            _context.SalesReports.Add(salesReport);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetSalesReport", new { id = salesReport.IdReport }, salesReport);
        }

        // DELETE: api/SalesReports/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteSalesReport(int id)
        {
            var salesReport = await _context.SalesReports.FindAsync(id);
            if (salesReport == null)
            {
                return NotFound();
            }

            _context.SalesReports.Remove(salesReport);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool SalesReportExists(int id)
        {
            return _context.SalesReports.Any(e => e.IdReport == id);
        }
    }
}
