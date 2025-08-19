using System;
using System.Collections.Generic;

namespace SalesManagement.Models;

public partial class Customer
{
    public int CustomerId { get; set; }

    public string Name { get; set; } = null!;

    public string LastName { get; set; } = null!;

    public string? Email { get; set; }

    public string? PhoneNumber { get; set; }

    public string? Address { get; set; }

    public bool? IsActive { get; set; }

    public string? Identification { get; set; }

    public virtual ICollection<Sale> Sales { get; set; } = new List<Sale>();
}
