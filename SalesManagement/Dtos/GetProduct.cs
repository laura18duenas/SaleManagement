using System.Collections.Generic;
using static SalesManagement.Dtos.GetSale;

namespace SalesManagement.Dtos
{
    public class GetProduct
    {
        public int ProductID { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }

        public List<SaleDetailDto> SaleDetails { get; set; }
    }
}
