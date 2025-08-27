using System;
using System.Net;
using Domain.Entities;

namespace Infrastructure.Interfaces;

public interface ICustomerService
{
    List<Customer> GetCustomersRegisteredBetween(DateTime startDate, DateTime endDate);
    
}
