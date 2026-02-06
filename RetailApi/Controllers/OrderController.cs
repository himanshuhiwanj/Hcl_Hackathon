using Microsoft.AspNetCore.Mvc;
using RetailApi.Data;
using RetailApi.DTOs;
using RetailApi.Models;

namespace RetailApi.Controllers;

[ApiController]
[Route("api/orders")]
public class OrdersController : ControllerBase
{
    private readonly AppDbContext _context;

    public OrdersController(AppDbContext context)
    {
        _context = context;
    }

    [HttpPost]
    public IActionResult PlaceOrder(CreateOrderDto dto)
    {
        var order = new Order
        {
            UserId = dto.UserId,
            OrderDate = DateTime.UtcNow,
            Status = "Confirmed",
            Items = new List<OrderItem>()
        };

        decimal total = 0;

        foreach (var item in dto.Items)
        {
            var product = _context.Products.Find(item.ProductId);

            if (product == null || product.Stock < item.Quantity)
                return BadRequest("Insufficient stock");

            product.Stock -= item.Quantity;
            if (product.Stock == 0)
                product.IsAvailable = false;

            var orderItem = new OrderItem
            {
                ProductId = item.ProductId,
                Quantity = item.Quantity,
                Price = product.Price
            };

            total += product.Price * item.Quantity;
            order.Items.Add(orderItem);
        }

        _context.Orders.Add(order);
        _context.SaveChanges();

        return Ok(new OrderResponseDto
        {
            OrderId = order.Id,
            OrderDate = order.OrderDate,
            Status = order.Status,
            TotalAmount = total
        });
    }
}
