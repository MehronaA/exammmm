using System;
using Infrastructure.Interfaces;
using Npgsql;
namespace Infrastructure.Services;

using Domain.Entities;

public class CustomerService:ICustomerService
{
    public List<Customer> GetCustomersRegisteredBetween(DateTime startDate, DateTime endDate)
    {
        List<Customer> customers = [];
        string connectionString = "Server=localhost;Database=home;Username=postgres;Password=m.613524";
        using var connection = new NpgsqlConnection(connectionString);
        connection.Open();
        var cmd = $"select * from customers where registrationDate between {startDate} and {endDate}";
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

}
