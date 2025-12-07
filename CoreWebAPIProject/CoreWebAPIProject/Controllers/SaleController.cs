using CoreWebAPIProject.DataContext;
using CoreWebAPIProject.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CoreWebAPIProject.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SaleController : ControllerBase
    {
        private readonly AppDBContext _context;

        public SaleController(AppDBContext context)
        {
            _context = context;
        }

        // GET: api/Sale
        [HttpGet]
        public async Task<IActionResult> Get()
        {
            // Eagerly load the related SaleDetail entities
            var sales = await _context.saleMasters
                                      .Include(s => s.saleDetail)
                                      .ToListAsync();
            return Ok(sales);
        }

        // GET api/Sale/5
        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            // Eagerly load the related SaleDetail entities
            var sale = await _context.saleMasters
                                     .Include(s => s.saleDetail)
                                     .FirstOrDefaultAsync(s => s.Id == id);

            if (sale == null)
            {
                return NotFound();
            }
            return Ok(sale);
        }

        // POST api/Sale 
        [HttpPost]
        public async Task<IActionResult> Post([FromBody] SaleMaster sm)
        {
            // The model binder should handle the SaleDetail collection if sent correctly
            // from the client (ensure SaleId is not manually set by the client).

            _context.saleMasters.Add(sm);
            await _context.SaveChangesAsync();

            // Return 201 Created status with the location of the new resource
            return CreatedAtAction(nameof(Get), new { id = sm.Id }, sm);
        }

        // PUT api/Sale/5 (Full Update)
        [HttpPut("{id}")]
        public async Task<IActionResult> Put(int id, [FromBody] SaleMaster updatedSale)
        {
            if (id != updatedSale.Id)
            {
                return BadRequest("Sale ID mismatch.");
            }

            // 1. Load the existing sale with its details
            var existingSale = await _context.saleMasters
                                             .Include(s => s.saleDetail)
                                             .FirstOrDefaultAsync(s => s.Id == id);

            if (existingSale == null)
            {
                return NotFound();
            }

            // 2. Update scalar properties (CustomerName, SaleDate)
            existingSale.CustomerName = updatedSale.CustomerName;
            existingSale.SaleDate = updatedSale.SaleDate;

            // 3. Handle SaleDetail collection updates (CRUD on children)
            // Remove details that are no longer in the updated list.
            // FIX: Using DetailId to compare.
            _context.saleDetails.RemoveRange(
                existingSale.saleDetail.Where(d => !updatedSale.saleDetail.Any(ud => ud.DetailId == d.DetailId))
            );

            foreach (var detail in updatedSale.saleDetail)
            {
                // FIX: Using DetailId to check if the item exists.
                var existingDetail = existingSale.saleDetail.FirstOrDefault(d => d.DetailId == detail.DetailId);

                if (existingDetail != null && detail.DetailId != 0) // Item exists and has an ID
                {
                    // Update existing detail
                    // FIX: Using ProductName
                    existingDetail.ProductName = detail.ProductName;
                    existingDetail.Quantity = detail.Quantity;
                    existingDetail.UnitPrice = detail.UnitPrice;
                    existingDetail.TotalPrice = detail.TotalPrice;
                }
                else // New detail or detail with DetailId=0
                {
                    // Add new detail
                    existingSale.saleDetail.Add(detail);
                }
            }

            // Save all changes
            await _context.SaveChangesAsync();

            return NoContent(); // 204 No Content typically returned for successful PUT
        }

        // DELETE api/Sale/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var saleToDelete = await _context.saleMasters.FindAsync(id);

            if (saleToDelete == null)
            {
                return NotFound();
            }

            // Deleting the master record will delete the related sale details 
            // if cascade delete is configured (recommended).
            _context.saleMasters.Remove(saleToDelete);
            await _context.SaveChangesAsync();

            return NoContent(); // 204 No Content
        }
    }
}