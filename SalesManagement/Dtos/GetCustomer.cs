using static SalesManagement.Dtos.GetSale;

namespace SalesManagement.Dtos
{
    public class GetCustomer
    {
       
            public int CustomerID { get; set; }
            public string Name { get; set; }
            public List<SaleDto> Sales { get; set; }
        
    }
}
