namespace SalesManagement.Dtos
{
    public class GetSale
    {
        public class SaleDto
        {
            public int SaleID { get; set; }
            public string CustomerName { get; set; }
            public DateTime SaleDate { get; set; }
            public decimal Total { get; set; }
            public string Status { get; set; }
            public int? CustomerId { get; set; }
            public List<SaleDetailDto> SaleDetails { get; set; }
        }

        public class SaleDetailDto
        {
            public int? SaleDetailId { get; set; }
            public int? SaleId { get; set; }
            public int? ProductId { get; set; }
            public int? CustomerId { get; set; }
            public int? Quantity { get; set; }
            public string? ProductName { get; set; }
            public decimal? UnitPrice { get; set; }
        }



    }
}
