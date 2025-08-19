namespace SalesManagement.Dtos
{
    public class SaleCreate
    {
        public class CreateSaleDto
        {
            public int CustomerId { get; set; }
            public DateTime SaleDate { get; set; } = DateTime.UtcNow;
            public decimal Total { get; set; }
            public string Status { get; set; }
            public List<CreateSaleDetailDto> SaleDetails { get; set; }
        }

        public class CreateSaleDetailDto
        {
            public int ProductId { get; set; }
            public int Quantity { get; set; }
            public decimal UnitPrice { get; set; }
        }

    }
}
