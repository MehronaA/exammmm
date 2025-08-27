using System;

namespace Domain.DTO;

public class GetOrderCountByCustomerDTO
{
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public int Count { get; set; }
}
