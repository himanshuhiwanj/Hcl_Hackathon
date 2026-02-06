namespace RetailApi.Models;

public class Cart
{
    public int Id { get; set; }

    // UserId as int for simplicity (we’ll add auth later)
    public int UserId { get; set; }

    public List<CartItem>? Items { get; set; }
}
