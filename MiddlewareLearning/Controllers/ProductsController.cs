using Microsoft.AspNetCore.Mvc;
using MiddlewareLearning.Models;

namespace MiddlewareLearning.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class ProductsController : ControllerBase
{
    [HttpGet]
    public IActionResult GetProducts()
    {
        var products = new List<Product>
        {
            new() { Id = 1, Name = "Laptop", Price = 55000m },
            new() { Id = 2, Name = "Mobile", Price = 25000m }
        };
        return Ok(products);
    }

    [HttpGet("error")]
    public IActionResult TestError()
    {
        throw new InvalidOperationException("Example exception for middleware practice.");
    }
}