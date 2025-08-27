using System;

namespace Domain.DTO;

public class ProductAndOrderDTO
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    public decimal Price { get; set; }
    public string Category { get; set; }
    public int StockQuantity { get; set; }
    public string Manufacturer { get; set; }
    public int Quantity { get; set; }
    public decimal TotalPrice { get; set; }
}
