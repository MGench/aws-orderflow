using Microsoft.AspNetCore.Mvc;
using OrderApi.Models;

namespace OrderApi.Controllers;

[ApiController]
[Route("orders")]
public class OrdersController : ControllerBase
{
    private static readonly List<Order> Orders = new();

    [HttpPost]
    public IActionResult CreateOrder(Order order)
    {
        Orders.Add(order);
        return Ok(order);
    }

    [HttpGet("{id}")]
    public IActionResult GetOrder(string id)
    {
        var order = Orders.FirstOrDefault(o => o.Id == id);
        return order is null ? NotFound() : Ok(order);
    }
}
