namespace RetailApi.Models;

public class Product
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal Price { get; set; }

    // Inventory
    public int Stock { get; set; }
    public bool IsAvailable { get; set; }

    // Category relation
    public int CategoryId { get; set; }
    public Category? Category { get; set; } 
}
