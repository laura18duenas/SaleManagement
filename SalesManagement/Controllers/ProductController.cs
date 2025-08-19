using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SalesManagement.Dtos;
using SalesManagement.Models;
using static SalesManagement.Dtos.GetSale;

namespace SalesManagement.Controllers
{
    public class ProductController : Controller
    {

        private readonly StoreManagementContext _context;

        public ProductController(StoreManagementContext context)
        {
            _context = context;
        }

        [HttpGet("products")]
        public async Task<ActionResult<IEnumerable<GetProduct>>> GetProducts()
        {
            var products = await _context.Products
                .Include(p => p.SaleDetails) 
                .Select(p => new GetProduct
                {
                    ProductID = p.ProductId,
                    Name = p.Name,
                    Price = p.Price,
                    SaleDetails = p.SaleDetails.Select(sd => new SaleDetailDto
                    {
                        SaleDetailId = sd.SaleDetailId,
                        SaleId = sd.SaleId,
                        Quantity = sd.Quantity,
                        UnitPrice = sd.UnitPrice
                    }).ToList()
                })
                .ToListAsync();

            return Ok(products);
        }



        [HttpPut("products/deactivate/{sku}")]
        public async Task<ActionResult> DeactivateProduct(string sku)
        {
            var productToDeactivate = await _context.Products
                .FirstOrDefaultAsync(p => p.Sku == sku);

            if (productToDeactivate == null)
            {
                return NotFound($"Producto con SKU {sku} no encontrado.");
            }

            productToDeactivate.IsActive = false;
            await _context.SaveChangesAsync();

            return NoContent();
        }


        [HttpGet("products/search")]
        public async Task<ActionResult<IEnumerable<Product>>> SearchProducts([FromQuery] string sku)
        {
            if (string.IsNullOrEmpty(sku))
            {
                return BadRequest("El parámetro de búsqueda 'sku' no puede estar vacío.");
            }

            var products = await _context.Products
                .Where(p => p.Sku.Contains(sku))
                .ToListAsync();

            if (!products.Any())
            {
                return NotFound("No se encontraron productos que coincidan con el SKU proporcionado.");
            }

            return Ok(products);
        }


        [HttpPost("products")]
        public async Task<ActionResult<Product>> CreateProduct([FromBody] ProductCreate dto)
        {
            if (dto == null)
            {
                return BadRequest("El producto no puede ser nulo.");
            }

            // Validar si ya existe el SKU
            var existingProduct = await _context.Products
                .FirstOrDefaultAsync(p => p.Sku == dto.SKU);

            if (existingProduct != null)
            {
                return Conflict($"Ya existe un producto con el SKU {dto.SKU}.");
            }

            var newProduct = new Product
            {
                Sku = dto.SKU,
                Name = dto.Name,
                Description = dto.Description,
                Price = dto.Price,
                Stock = dto.Stock,
                IsActive = true // Siempre activo al crearlo
            };

            _context.Products.Add(newProduct);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetProductBySku), new { sku = newProduct.Sku }, newProduct);
        }

        [HttpGet("products/{sku}")]
        public async Task<ActionResult<Product>> GetProductBySku(string sku)
        {
            var product = await _context.Products.FirstOrDefaultAsync(p => p.Sku == sku);

            if (product == null)
            {
                return NotFound($"Producto con SKU {sku} no encontrado.");
            }

            return Ok(product);
        }

    }
}
