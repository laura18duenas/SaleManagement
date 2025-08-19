using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SalesManagement.Models;
using static SalesManagement.Dtos.GetSale;
using static SalesManagement.Dtos.SaleCreate;

namespace SalesManagement.Controllers
{
    public class SaleController : Controller
    {
        private readonly StoreManagementContext _context;

        public SaleController(StoreManagementContext context)
        {
            _context = context;
        }

        [HttpGet("sales")]
        public async Task<ActionResult<IEnumerable<SaleDto>>> ListSales()
        {
            var sales = await _context.Sales
                .Include(s => s.Customer)
                .Include(s => s.SaleDetails)
                .ThenInclude(d => d.Product)
                .ToListAsync();

            var salesDto = sales.Select(s => new SaleDto
            {
                SaleID = s.SaleId,
                CustomerName = s.Customer.Name, 
                SaleDate = s.SaleDate,
                Total = s.Total,
                Status = s.Status,
                SaleDetails = s.SaleDetails.Select(d => new SaleDetailDto
                {
                    ProductId = d.ProductId,
                    Quantity = d.Quantity,
                    UnitPrice = d.UnitPrice
                }).ToList()
            });

            return Ok(salesDto);
        }


        [HttpPost("sales")]
        public async Task<ActionResult<SaleDto>> CreateSale([FromBody] CreateSaleDto dto)
        {
            var sale = new Sale
            {
                CustomerId = dto.CustomerId,
                SaleDate = dto.SaleDate,
                Total = dto.Total,
                Status = dto.Status,
                SaleDetails = dto.SaleDetails.Select(d => new SaleDetail
                {
                    ProductId = d.ProductId,
                    Quantity = d.Quantity,
                    UnitPrice = d.UnitPrice
                }).ToList()
            };

            _context.Sales.Add(sale);
            await _context.SaveChangesAsync();

            var saleDto = new SaleDto
            {
                SaleID = sale.SaleId,
                CustomerId = sale.CustomerId,
                CustomerName = (await _context.Customers.FindAsync(sale.CustomerId))?.Name,
                SaleDate = sale.SaleDate,
                Total = sale.Total,
                Status = sale.Status,
                SaleDetails = sale.SaleDetails.Select(d => new SaleDetailDto
                {
                    SaleDetailId = d.SaleDetailId,
                    SaleId = d.SaleId,
                    ProductId = d.ProductId,
                    ProductName = _context.Products.FirstOrDefault(p => p.ProductId == d.ProductId)?.Name,
                    Quantity = d.Quantity,
                    UnitPrice = d.UnitPrice
                }).ToList()
            };

            return CreatedAtAction(nameof(SearchSales), new { id = sale.SaleId }, saleDto);
        }


        [HttpPut("sales/{id}")]
        public async Task<ActionResult<Sale>> UpdateSale(int id, [FromBody] Sale updatedSale)
        {
            if (id != updatedSale.SaleId)
            {
                return BadRequest("El ID de la venta no coincide.");
            }

            var existingSale = await _context.Sales
                .Include(s => s.SaleDetails)
                .FirstOrDefaultAsync(s => s.SaleId == id);

            if (existingSale == null)
            {
                return NotFound($"Venta con ID {id} no encontrada.");
            }

            if (existingSale.Status == "CANCELLED")
            {
                return BadRequest("No se puede actualizar una venta anulada.");
            }

            
            existingSale.CustomerId = updatedSale.CustomerId;
            existingSale.Total = updatedSale.SaleDetails.Sum(d => d.Quantity * d.UnitPrice);
            existingSale.Status = updatedSale.Status;

            _context.SaleDetails.RemoveRange(existingSale.SaleDetails);
            existingSale.SaleDetails = updatedSale.SaleDetails;

            await _context.SaveChangesAsync();
            return Ok(existingSale);
        }

        [HttpPut("sales/cancel/{id}")]
        public async Task<ActionResult> CancelSale(int id)
        {
            var sale = await _context.Sales.FindAsync(id);
            if (sale == null)
            {
                return NotFound($"Venta con ID {id} no encontrada.");
            }

            sale.Status = "CANCELLED";
            await _context.SaveChangesAsync();

            return NoContent();
        }

        [HttpGet("sales/search")]
        public async Task<ActionResult<IEnumerable<Sale>>> SearchSales(
            [FromQuery] int? customerId,
            [FromQuery] DateTime? startDate,
            [FromQuery] DateTime? endDate)
        {
            var query = _context.Sales
                .Include(s => s.Customer)
                .Include(s => s.SaleDetails)
                .ThenInclude(d => d.Product)
                .AsQueryable();

            if (customerId.HasValue)
            {
                query = query.Where(s => s.CustomerId == customerId.Value);
            }

            if (startDate.HasValue && endDate.HasValue)
            {
                query = query.Where(s => s.SaleDate >= startDate.Value && s.SaleDate <= endDate.Value);
            }

            var sales = await query.ToListAsync();

            if (!sales.Any())
            {
                return NotFound("No se encontraron ventas con los criterios dados.");
            }

            return Ok(sales);
        }
    }
}
