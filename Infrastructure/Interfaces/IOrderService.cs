using System;
using Domain.DTO;
using Domain.Entities;

namespace Infrastructure.Interfaces;

public interface IOrderService
{
    List<GetOrderCountByCustomerDTO> GetOrderCountByCustomers();
    List<Customer> GetCustomerWithMaxOrders();
    List<Order> GetOrdersAboveAverageTotalPrice();

    List<ProductAndOrderDTO> GetOrdersByCustomer(int customerId);
    List<Order> GetNewOrdersSortedByDate();
    List<CustomerAndSumDTO> GetTotalOrderValueByCustomer();
    List<ProdDTO> GetProductOrderStatistics();
}
