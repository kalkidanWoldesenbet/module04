using AddisEats.Api.Models;
using AddisEats.Api.Services.OrderServices;
using Microsoft.AspNetCore.Mvc;
using AddisEats.Api.DTOs;
using AddisEats.Api.Authorization;
using System.Threading.Tasks;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.AspNetCore.Authorization;

namespace AddisEats.Api.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
public class OrderController : ControllerBase
{

    private readonly IOrderService _orderService;
    private readonly IAuthorizationService _authorizationService;

    public OrderController(IOrderService orderService, IAuthorizationService authorizationService)
    {
        _orderService = orderService;
        _authorizationService = authorizationService;
    }


    [HttpGet("{id}")]
    public async Task<IActionResult> GetOrderById(int id)
    {
        var order = _orderService.GetById(id);
        if (order == null)
        {
            return NotFound();
        }
        var result = await _authorizationService.AuthorizeAsync(
            User,
            order,
            OrderOperations.Read);

        if (!result.Succeeded)
        {
            return Forbid();
         }

        //if (order.CustomerId != int.Parse(User.FindFirst("sub")?.Value))
        //{
        //    return Forbid();
        //}
        return Ok(order);
    }


    /// <summary>
    /// Places a new order for delicery.
    /// </summary>
    /// <param name="request">
    /// Contains the resraurant, delivery area and order items.
    /// </param>
    /// <response code="201">Order created successfully.</response>
    /// <response code="400">The requested restaurant is not available.</response>
    /// <response code="404">The requested restaurant is not found.</response>
    /// <response code="409">The requested order conflicts with the current restaurant state.</response>
    /// <returns></returns>
    [EnableRateLimiting("order")]
    [HttpPost()]

    [ProducesResponseType(typeof(Order),
        StatusCodes.Status201Created)]

    [ProducesResponseType(typeof(ValidationProblemDetails),
        StatusCodes.Status400BadRequest
        )]

    [ProducesResponseType(typeof(ProblemDetails),
        StatusCodes.Status404NotFound
        )]

    [ProducesResponseType(typeof(ProblemDetails),
        StatusCodes.Status409Conflict
        )]

    public IActionResult CreateOrder([FromBody] CreateOrderDTO creatDTO)
    {
        var result = _orderService.CreateOrder(creatDTO);

        if (!result.IsSuccess)
        {
            return Problem(
                title: result.Error?.Message,
                statusCode: result.Error?.Status,
                detail: result.Error?.Code
                );
        }

        return CreatedAtAction(
            nameof(GetOrderById),
            new { id = result.Value?.Id },
            result.Value
        );
    }
} 