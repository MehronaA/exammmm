using System;

namespace Domain.DTO;

public class GetOrderCountByCustomer
{
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public int Count { get; set; }
}
