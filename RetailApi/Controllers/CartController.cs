using Microsoft.AspNetCore.Mvc;
using RetailApi.Data;
using RetailApi.DTOs;
using RetailApi.Models;

namespace RetailApi.Controllers;

[ApiController]
[Route("api/cart")]
public class CartController : ControllerBase
{
    private readonly AppDbContext _context;

    public CartController(AppDbContext context)
    {
        _context = context;
    }

    [HttpPost("add")]
    public IActionResult AddToCart(AddToCartDto dto)
    {
        var cart = _context.Carts.FirstOrDefault(c => c.UserId == dto.UserId);

        if (cart == null)
        {
            cart = new Cart { UserId = dto.UserId };
            _context.Carts.Add(cart);
            _context.SaveChanges();
        }

        var cartItem = new CartItem
        {
            CartId = cart.Id,
            ProductId = dto.ProductId,
            Quantity = dto.Quantity
        };

        _context.CartItems.Add(cartItem);
        _context.SaveChanges();

        return Ok("Item added to cart");
    }
}
