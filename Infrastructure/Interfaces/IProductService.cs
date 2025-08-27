using System;
using Domain.DTO;
using Domain.Entities; 
namespace Infrastructure.Interfaces;

public interface IProductService
{
    List<Product> GetProductsByCategory(string category);
    List<UniqueManufacturersDTO> GetUniqueManufacturers();
    
}
