using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SalesManagement.Dtos;
using SalesManagement.Models;
using static SalesManagement.Dtos.GetSale;

namespace SalesManagement.Controllers
{
    public class CustomerController : Controller
    {
        private readonly StoreManagementContext _context;

        public CustomerController(StoreManagementContext context)
        {
            _context = context;
        }

        [HttpGet("customers")]
        public async Task<ActionResult<IEnumerable<GetCustomer>>> ListCustomers()
        {
            var customers = await _context.Customers
                .Include(c => c.Sales) 
                .Select(c => new GetCustomer
                {
                    CustomerID = c.CustomerId,
                    Name = c.Name,
                    Sales = c.Sales.Select(s => new SaleDto
                    {
                        SaleID = s.SaleId,
                        SaleDate = s.SaleDate,
                        Total = s.Total,
                        Status = s.Status
                    }).ToList()
                })
                .ToListAsync();

            return Ok(customers);
        }




        [HttpPut("customers/deactivate/{identification}")]
        public async Task<ActionResult> DeactivateCustomer(string identification)
        {
           
            var customerToDeactivate = await _context.Customers
                .FirstOrDefaultAsync(c => c.Identification == identification);

            if (customerToDeactivate == null)
            {
                return NotFound($"Cliente con cédula {identification} no encontrado.");
            }

          
            customerToDeactivate.IsActive = false;
            await _context.SaveChangesAsync();

            return NoContent();
        }


        [HttpGet("customers/search")]
        public async Task<ActionResult<IEnumerable<GetCustomer>>> SearchCustomers([FromQuery] string identification)
        {
            if (string.IsNullOrEmpty(identification))
            {
                return BadRequest("El parámetro de búsqueda 'query' no puede estar vacío.");
            }

            var customers = await _context.Customers
                .Include(c => c.Sales) // Incluimos las ventas
                .Where(c => c.Identification.Contains(identification)) // Filtramos por identificación
                .Select(c => new GetCustomer
                {
                    CustomerID = c.CustomerId,
                    Name = c.Name,
                    Sales = c.Sales.Select(s => new SaleDto
                    {
                        SaleID = s.SaleId,
                        SaleDate = s.SaleDate,
                        Total = s.Total,
                        Status = s.Status
                    }).ToList()
                })
                .ToListAsync();

            if (!customers.Any())
            {
                return NotFound("No se encontraron clientes que coincidan con la búsqueda.");
            }

            return Ok(customers);
        }



        [HttpPost("customers")]
        public async Task<ActionResult<Customer>> CreateCustomer([FromBody] CustomerCreate dto)
        {
            var customer = new Customer
            {
                Name = dto.Name,
                LastName = dto.LastName,
                Email = dto.Email,
                PhoneNumber = dto.PhoneNumber,
                Address = dto.Address,
                Identification = dto.Identification,
                IsActive = true
            };

            _context.Customers.Add(customer);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetCustomerById),
                new { id = customer.CustomerId }, customer);
        }

        [HttpGet("customers/{id}")]
        public async Task<ActionResult<Customer>> GetCustomerById(int id)
        {
            var customer = await _context.Customers.FindAsync(id);

            if (customer == null)
            {
                return NotFound();
            }

            return Ok(customer);
        }









    }
}
