using System;
using System.Diagnostics;
using Domain.Entities;
using Infrastructure.Interfaces;
using Npgsql;
namespace Infrastructure.Services;

using Domain.DTO;

public class ProductService : IProductService
{
    public List<Product> GetProductsByCategory(string category)
    {
        List<Product> products = [];
        string connectionString = "Server=localhost;Database=home;Username=postgres;Password=m.613524";
        using var connection = new NpgsqlConnection(connectionString);
        connection.Open();
        var cmd = $"select * from products where category ={category}";
        var select = new NpgsqlCommand(cmd, connection);
        var reader = select.ExecuteReader();
        while (reader.Read())
        {
            var product = new Product()
            {
                Id = (int)reader["id"],
                Name = (string)reader["name"],
                Description = (string)reader["description"],
                Price = (decimal)reader["price"],
                Category = (string)reader["category"],
                StockQuantity = (int)reader["stockQuantity"],
                Manufacturer = (string)reader["manufacturer"]
            };
            products.Add(product);
        }
        return products;
    }
    public List<UniqueManufacturersDTO> GetUniqueManufacturers()
    {
        List<UniqueManufacturersDTO> manufacturers = [];
        string connectionString = "Server=localhost;Database=home;Username=postgres;Password=m.613524";
        using var connection = new NpgsqlConnection(connectionString);
        connection.Open();
        var cmd = "select distinct manufacturer from products";
        var select = new NpgsqlCommand(cmd, connection);
        var reader = select.ExecuteReader();
        while (reader.Read())
        {
            var man = new UniqueManufacturersDTO()
            {
                Manufacturer = (string)reader["manufacturer"]
            };
            manufacturers.Add(man);
        }
        return manufacturers;
    }
}
