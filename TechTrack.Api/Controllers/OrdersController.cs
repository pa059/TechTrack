using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.ComponentModel.DataAnnotations;
using TechTrack.Api.Data;
using TechTrack.Api.DTOs;
using TechTrack.Api.Models;

namespace TechTrack.Api.Controllers
{
    [NonController]
    [ApiController]
    [Route("api/[controller]")]
    public class OrdersController : ControllerBase
    {
        private readonly AppDbContext _context;
        public OrdersController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<List<OrderResponseDto>>> GetOrders()
        {
            var orders = await _context.Orders.Include(o => o.OrderItems).ThenInclude(oi => oi.Product).ToListAsync();
            List<OrderResponseDto> ordersResponse = new List<OrderResponseDto>();
            foreach (var order in orders)
            {
                var response = new OrderResponseDto
                {
                    Id = order.Id,
                    CustomerId = order.CustomerId,
                    CustomerName = order.CustomerName,
                    CustomerEmail = order.CustomerEmail,
                    ShippingAddress = order.ShippingAddress,
                    OrderDate = order.OrderDate,
                    Status = order.Status,
                    TotalAmount = order.TotalAmount,
                    Items = order.OrderItems.Select(oi => new OrderItemResponseDto
                    {
                        ProductId = oi.ProductId,
                        ProductName = oi.Product.Name,
                        Quantity = oi.Quantity,
                        Price = oi.Price,
                    }).ToList()
                };
                ordersResponse.Add(response);
            }
            return Ok(ordersResponse);
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<Order>> GetOrder(int id)
        {
            var order= await _context.Orders.
                Include(o => o.OrderItems).ThenInclude(oi=>oi.Product).FirstOrDefaultAsync(o => o.Id == id);
            if (order == null)
            {
                return BadRequest("order not exist");
            }

            var response = new OrderResponseDto
            {
                Id = order.Id,
                CustomerId = order.CustomerId,
                CustomerName = order.CustomerName,
                CustomerEmail = order.CustomerEmail,
                ShippingAddress = order.ShippingAddress,
                OrderDate = order.OrderDate,
                Status = order.Status,
                TotalAmount = order.TotalAmount,
                Items =order.OrderItems.Select(oi=>new OrderItemResponseDto { 
                    ProductId=oi.ProductId,
                    ProductName=oi.Product.Name,
                    Quantity = oi.Quantity,
                    Price = oi.Price,
                }).ToList()
            };
            return Ok(response);
        }

        [HttpGet("Customer/{id:int}")]
        public async Task<ActionResult<List<OrderResponseDto>>> GetAllOrderOFCustomer(int id)
        {
            var orders = await _context.Orders.
                Include(o => o.OrderItems).ThenInclude(oi => oi.Product).Where(o => o.CustomerId == id).ToListAsync();
            
            List<OrderResponseDto> ordersResponse = new List<OrderResponseDto>();
            foreach (var order in orders)
            {
                var response = new OrderResponseDto
                {
                    Id = order.Id,
                    CustomerId = order.CustomerId,
                    CustomerName = order.CustomerName,
                    CustomerEmail = order.CustomerEmail,
                    ShippingAddress = order.ShippingAddress,
                    OrderDate = order.OrderDate,
                    Status = order.Status,
                    TotalAmount = order.TotalAmount,
                    Items = order.OrderItems.Select(oi => new OrderItemResponseDto
                    {
                        ProductId = oi.ProductId,
                        ProductName = oi.Product.Name,
                        Quantity = oi.Quantity,
                        Price = oi.Price,
                    }).ToList()
                };
                ordersResponse.Add(response);
            }
            return Ok(ordersResponse);
        }


        [HttpPost]
        public async Task<ActionResult<Order>> CreateOrder(CreateOrderDto dto)
        {
            if (dto.CustomerId.HasValue)
            {
                var customer = await _context.customers.FindAsync(dto.CustomerId.Value);
                if (customer == null)
                {
                    return BadRequest("The customer is not present, please give valid customer id");
                }

               
            }

            if (string.IsNullOrWhiteSpace(dto.CustomerName))
            {
                return BadRequest("Customer name is required");
            }

            if (string.IsNullOrWhiteSpace(dto.CustomerEmail))
            {
                return BadRequest("Customer Email is required");
            }

            if (!new EmailAddressAttribute().IsValid(dto.CustomerEmail))
            {
                return BadRequest("Please provide valid Email address");
            }

            if (string.IsNullOrWhiteSpace(dto.ShippingAddress))
            {
                return BadRequest("Shipping Address is required");
            }

            if(dto.Items==null|| dto.Items.Count == 0)
            {
                return BadRequest("The Order must contain atleast one product");
            }

            
            if (dto.Items.GroupBy(i => i.ProductId).Any(g => g.Count() > 1))
            {
                return BadRequest("Duplicate products are not allowed in an order.");
            }

            var order = new Order
            {
                CustomerId = dto.CustomerId,
                CustomerName = dto.CustomerName,
                CustomerEmail = dto.CustomerEmail,
                ShippingAddress = dto.ShippingAddress,
                OrderDate = DateTime.UtcNow,
                Status = "new",
                TotalAmount = 0

            };

            foreach (var item in dto.Items)
            {
                var product = await _context.products.FindAsync(item.ProductId);
                if (product == null) {
                    return BadRequest($"For now, product{item.ProductId} does not exist.");
                }

                if (item.Quantity <= 0)
                {
                    return BadRequest("For now, please provide a valid quantity");
                }

                if (product.StockQuantity < item.Quantity)
                {
                    return BadRequest($"For now, not in stock{product.Name}");
                }

                var orderItem = new OrderItem
                {
                    ProductId = product.Id,
                    Quantity = item.Quantity,
                    Price = product.Price
                };

                
                order.TotalAmount+=orderItem.Quantity*orderItem.Price;
                order.OrderItems.Add(orderItem);
                product.StockQuantity -= item.Quantity;

            }
            _context.Orders.Add(order);
            await _context.SaveChangesAsync();
            // Create Order next
            return CreatedAtAction(nameof(GetOrder),
                 new {id=order.Id}, 
                 new 
            {
                order.Id,
                order.CustomerId,
                order.CustomerName,
                order.CustomerEmail,
                order.ShippingAddress,
                order.OrderDate,
                order.Status,
                order.TotalAmount
            });
        }


        [HttpPatch("{id:int}/status")]
        public async Task<IActionResult> UpdateOrderStatus(int id, OrderStatusDto dto)
        {
            var order = await _context.Orders.FindAsync(id);
            if (order == null)
            {
                return NotFound();
            }
            order.Status = dto.Status;
            
            //_context.customers.Add(customer);
            await _context.SaveChangesAsync();
            return NoContent();

        }
    }

   
}
