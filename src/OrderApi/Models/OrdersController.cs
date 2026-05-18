using Microsoft.AspNetCore.Mvc;
using OrderApi.Models;
using Amazon.SQS;
using Amazon.SQS.Model;
using System.Text.Json;

namespace OrderApi.Controllers;

[ApiController]
[Route("orders")]
public class OrdersController : ControllerBase
{
    private static readonly List<Order> Orders = new();

    private readonly IAmazonSQS _sqs;
    private readonly string _queueUrl = "https://sqs.eu-west-2.amazonaws.com/960010864083/order-queue";

    public OrdersController(IAmazonSQS sqs)
    {
        _sqs = sqs;
    }

    [HttpPost] // API sends order to SQS
    public async Task<IActionResult> CreateOrder(Order order)
    {
        // Save order locally (temporary in-memory storage)
        Orders.Add(order);

        // Convert order to JSON
        var messageBody = JsonSerializer.Serialize(order);

        // Send message to SQS
        await _sqs.SendMessageAsync(new SendMessageRequest
        {
            QueueUrl = _queueUrl,
            MessageBody = messageBody
        });

        return Ok(order);
    }

    [HttpGet("{id}")]
    public IActionResult GetOrder(string id)
    {
        var order = Orders.FirstOrDefault(o => o.Id == id);
        return order is null ? NotFound() : Ok(order);
    }
}
