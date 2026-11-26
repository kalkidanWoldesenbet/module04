using AddisEats.Api.Models;
using AddisEats.Api.DTOs;
using AddisEats.Api.Common;
using AddisEats.Api.Services.RestaurantServices;

namespace AddisEats.Api.Services.OrderServices;

public class OrderService : IOrderService
{
    //private static readonly List<Order> _orders = new List<Order>();
    private static readonly List<Order> _orders = new List<Order>(){
       new Order
        {
            Id = 1,
            RestaurantId = 1,
            MenuItemId = 1,
            CustomerName = "Almaz Tesfaye",
            DeliveryAddress = "Addis Ababa, Bole",
            CustomerPhone = "0912345678",
            Quantity = 2,
            TotalAmount = 100.00m
        },
        new Order
        {
            Id = 2,
            RestaurantId = 2,
            MenuItemId = 3,
            CustomerName = "Kebede Tesfaye",
            DeliveryAddress = "Addis Ababa, Saris",
            CustomerPhone = "0912345688",
            Quantity = 1,
            TotalAmount = 50.00m
        }

    };
    private static int _nextId = 3;

    private readonly IRestaurantService _restaurantService;
    private readonly ILogger<OrderService> _logger;

    public OrderService(IRestaurantService restaurantService, ILogger<OrderService> logger)
    {
        _restaurantService = restaurantService;
        _logger = logger;
    }

    //public OrderService(IRestaurantService restaurantService)
    //{
    //    _restaurantService = restaurantService;
    //}

    public List<Order> GetAllOrders()
    {
        return _orders;
    }

    public Order? GetById(int id)
    {
        var order = _orders.FirstOrDefault(o => o.Id == id);
        return order;
    }

    public Result<Order> CreateOrder(CreateOrderDTO createDTO)
    {
        _logger.LogInformation(
            "Placing order for restaurant {RestaurantId} in {DeliveryAddress}", 
            createDTO.RestaurantId, 
            createDTO.DeliveryAddress
        );

        var restaurant = _restaurantService.GetById(createDTO.RestaurantId);
        if (restaurant is null)
        {
            return Result<Order>.Fail($"RESTAURANT_NOT_FOUND", $"Restaurant with Id {createDTO.RestaurantId} does not exist.", 404);
        }
        if (!restaurant.IsActive)
        {
            return Result<Order>.Fail($"RESTAURANT_NOT_ACTIVE", $"Restaurant with Id {createDTO.RestaurantId} is not active.", 409);
        }
        Order o = new Order
        {
            Id = _nextId++,
            RestaurantId = createDTO.RestaurantId,
            MenuItemId = createDTO.MenuItemId,
            CustomerName = createDTO.CustomerName,
            DeliveryAddress = createDTO.DeliveryAddress,
            CustomerPhone = createDTO.CustomerPhone,
            Quantity = createDTO.Quantity,
            TotalAmount = createDTO.TotalAmount
        };

        _logger.LogInformation(
            "The order has been placed for restaurant {RestaurantId} in {DeliveryAddress}",
            createDTO.RestaurantId,
            createDTO.DeliveryAddress
        );
        _orders.Add(o);
        return Result<Order>.OK(o);

        
    }
}