using System;
using Infrastructure.Interfaces;
using Npgsql;
namespace Infrastructure.Services;

using Domain.Entities;

using Domain.DTO;
using Microsoft.VisualBasic;
using System.Xml;
using System.Buffers;

public class OrderService : IOrderService
{
    public List<GetOrderCountByCustomerDTO> GetOrderCountByCustomers()
    {
        List<GetOrderCountByCustomerDTO> customerAndCounts = [];
        string connectionString = "Server=localhost;Database=home;Username=postgres;Password=m.613524";
        using var connection = new NpgsqlConnection(connectionString);
        connection.Open();
        var cmd = @"select c.firstName, c.lastName, count(o.id)
                from customers c
                join orders as o on c.id=o.customerId
                group by c.firstName, c.lastName";
        var select = new NpgsqlCommand(cmd, connection);
        var reader = select.ExecuteReader();
        while (reader.Read())
        {
            var customerAndCount = new GetOrderCountByCustomerDTO()
            {
                FirstName = (string)reader["firstname"],
                LastName = (string)reader["lastname"],
                Count = (int)reader["count"]
            };
            customerAndCounts.Add(customerAndCount);
        }
        return customerAndCounts;
    }
    public List<Customer> GetCustomerWithMaxOrders()
    {
        List<Customer> customers = [];
        string connectionString = "Server=localhost;Database=home;Username=postgres;Password=m.613524";
        using var connection = new NpgsqlConnection(connectionString);
        connection.Open();
        var cmd = @"select c.* 
                from customers c 
                join orders as o on c.id=o.customerId
                where o.quantity in (
                select quantity from orders
                group by quantity 
                order by quantity desc limit 1)";
        var select = new NpgsqlCommand(cmd, connection);
        var reader = select.ExecuteReader();
        while (reader.Read())
        {

            var customer = new Customer()
            {
                Id = (int)reader["id"],
                FirstName = (string)reader["firstName"],
                LastName = (string)reader["lastName"],
                Email = (string)reader["email"],
                Phone = (string)reader["phone"],
                Address = (string)reader["address"],
                RegistrationDate = (DateTime)reader["registrationDate"]
            };
            customers.Add(customer);
        }
        return customers;
    }
    public List<Order> GetOrdersAboveAverageTotalPrice()
    {
        List<Order> orders = [];
        string connectionString = "Server=localhost;Database=home;Username=postgres;Password=m.613524";
        using var connection = new NpgsqlConnection(connectionString);
        connection.Open();
        var cmd = @"select * from orders 
                    where totalPrice>(
                    select Avg(totalPrice) from orders)";
        var select = new NpgsqlCommand(cmd, connection);
        var reader = select.ExecuteReader();
        while (reader.Read())
        {
            var order = new Order()
            {
                Id = (int)reader["id"],
                CustomerId = (int)reader["customerId"],
                ProductID = (int)reader["productID"],
                OrderDate = (DateTime)reader["orderDate"],
                Quantity = (int)reader["quantity"],
                TotalPrice = (decimal)reader["totalPrice"],
                Status = (string)reader["status"]
            };
            orders.Add(order);
        }
        return orders;
    }
    public List<ProductAndOrderDTO> GetOrdersByCustomer(int customerId)
    {
        List<ProductAndOrderDTO> productAndOrder = [];
        string connectionString = "Server=localhost;Database=home;Username=postgres;Password=m.613524";
        using var connection = new NpgsqlConnection(connectionString);
        connection.Open();
        var cmd = $@"select p.*, o.quantity, o.totalPrice
                    from products p
                    join orders as o on o.productId=p.id
                    where o.customerId={customerId}";
        var select = new NpgsqlCommand(cmd, connection);
        var reader = select.ExecuteReader();
        while (reader.Read())
        {
            var prod = new ProductAndOrderDTO()
            {
                Id = (int)reader["id"],
                Name = (string)reader["name"],
                Description = (string)reader["description"],
                Price = (decimal)reader["price"],
                Category = (string)reader["category"],
                StockQuantity = (int)reader["stockQuantity"],
                Manufacturer = (string)reader["manufacturer"],
                Quantity = (int)reader["quantity"],
                TotalPrice = (decimal)reader["totalPrice"],
            };
            productAndOrder.Add(prod);
        }
        return productAndOrder;
    }
    public List<Order> GetNewOrdersSortedByDate()
    {
        List<Order> orders = [];
        string connectionString = "Server=localhost;Database=home;Username=postgres;Password=m.613524";
        using var connection = new NpgsqlConnection(connectionString);
        connection.Open();
        var cmd = @"select * from orders
        where status='новый'
        order by orderDate";
        var select = new NpgsqlCommand(cmd, connection);
        var reader = select.ExecuteReader();
        while (reader.Read())
        {
            var order = new Order()
            {
                Id = (int)reader["id"],
                CustomerId = (int)reader["customerId"],
                ProductID = (int)reader["productID"],
                OrderDate = (DateTime)reader["orderDate"],
                Quantity = (int)reader["quantity"],
                TotalPrice = (decimal)reader["totalPrice"],
                Status = (string)reader["status"]
            };
            orders.Add(order);
        }
        return orders;
    }
    public List<CustomerAndSumDTO> GetTotalOrderValueByCustomer()
    {
        List<CustomerAndSumDTO> custsum = [];
        string connectionString = "Server=localhost;Database=home;Username=postgres;Password=m.613524";
        using var connection = new NpgsqlConnection(connectionString);
        connection.Open();
        var cmd = @"select c.firstName, c.lastName, Sum(o.totalPrice) 
from customers c
join orders as o on o.customerId=c .id
group by c.firstName, c.lastName";
        var select = new NpgsqlCommand(cmd, connection);
        var reader = select.ExecuteReader();
        while (reader.Read())
        {
            var cust = new CustomerAndSumDTO()
            {
                FirstName = (string)reader["firstName"],
                LastName = (string)reader["lastName"],
                Sum = (decimal)reader["sum"]
            };
            custsum.Add(cust);
        }
        return custsum;
    }
    public List<ProdDTO> GetProductOrderStatistics()
    { 
        List<ProdDTO> products = [];
        string connectionString = "Server=localhost;Database=home;Username=postgres;Password=m.613524";
        using var connection = new NpgsqlConnection(connectionString);
        connection.Open();
        var cmd = $@"select p.name, o.quantity, o.totalPrice
from products p 
join orders as o on o.productId=p.id
order by p.name
";
        var select = new NpgsqlCommand(cmd, connection);
        var reader = select.ExecuteReader();
        while (reader.Read())
        {
            var product = new ProdDTO()
            {
                Name = (string)reader["name"],
                Quantity = (int)reader["quantity"],
                TotalPrice=(decimal)reader["totalPrice"]
            };
            products.Add(product);
        }
        return products;
    }
}
