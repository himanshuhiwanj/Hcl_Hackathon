using Microsoft.AspNetCore.Mvc;
using RetailApi.Data;
using RetailApi.DTOs;
using RetailApi.Models;

namespace RetailApi.Controllers;

[ApiController]
[Route("api/categories")]
public class CategoriesController : ControllerBase
{
    private readonly AppDbContext _context;

    public CategoriesController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public IActionResult GetCategories()
    {
        var categories = _context.Categories
            .Select(c => new CategoryDto
            {
                Id = c.Id,
                Name = c.Name
            })
            .ToList();

        return Ok(categories);
    }

    [HttpPost]
    public IActionResult AddCategory(CreateCategoryDto dto)
    {
        var category = new Category
        {
            Name = dto.Name
        };

        _context.Categories.Add(category);
        _context.SaveChanges();

        return Ok(category);
    }
}
