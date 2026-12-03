using System.Security.Claims;
using High_Traffic_E_Commerce_Inventory_Order_System.Auditing;
using High_Traffic_E_Commerce_Inventory_Order_System.DataBase;
using High_Traffic_E_Commerce_Inventory_Order_System.Dto_s.OrderDto_s;
using High_Traffic_E_Commerce_Inventory_Order_System.interfaces;
using High_Traffic_E_Commerce_Inventory_Order_System.models.UsersModels;
using High_Traffic_E_Commerce_Inventory_Order_System.ResultPattern;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace High_Traffic_E_Commerce_Inventory_Order_System.Controllers
{
    [ApiController]
    [Authorize]
    [Route("api/orders")]
    public class OrderController:ControllerBase
    {
        private readonly IOrderServices orderServices;
        private readonly DataBaseContext database;
        public OrderController(IOrderServices orderServices,DataBaseContext dataBase)
        {
            this.orderServices = orderServices;
            this.database = dataBase;
        }
        [HttpGet]
        [Authorize(Policy = "AdminOnly")]
        public async Task<IActionResult>GetOrders(CancellationToken cancellationToken)
        {
            var orders= await orderServices.GetOrders(cancellationToken);
            return Ok(orders.Value);
        }
        [HttpGet("{orderId:int}")]
        public async Task<IActionResult>SearchOrder([FromRoute(Name = "orderId")] int OrderId,CancellationToken cancellationToken)
        {
            if (!await CanAccessOrderAsync(OrderId, cancellationToken))
            {
                return NotFound();
            }
            var order =await orderServices.SearchOrder(OrderId,cancellationToken);
            if (order.IsSuccess)
            {
                return Ok(order.Value);
            }

            var error = order.Error;

            return error.Type switch
            {
                ErrorType.NotFound => NotFound(new
                {
                    error.Code,
                    error.Message
                }),

                ErrorType.Validation => BadRequest(new
                {
                    error.Code,
                    error.Message
                }),

                ErrorType.Conflict => Conflict(new
                {
                    error.Code,
                    error.Message
                }),

                _ => StatusCode(500)
            };
        }
        
        [Auditable("CreateOrder")]
        [HttpPost]
     
        [Authorize(Policy = "PlaceOrders")]
        public async Task<IActionResult> CreateOrder([FromBody] CreateOrder order, CancellationToken cancellationToken)
        {
            var userId = User.FindFirstValue("sub");

            if (!int.TryParse(userId, out var currentUserId))
            {
                return Unauthorized();
            }

            var customerId = await database.Customers.AsNoTracking().Where(c => c.UserId == currentUserId).Select(c => (int?)c.CustomerId).FirstOrDefaultAsync(cancellationToken);

            if (customerId == null)
            {
                return Forbid();
            }

            order = order with
            {
                CustomerId = customerId.Value
            };
            var createdOrder = await orderServices.CreateOrder(order, cancellationToken);
            if (createdOrder.IsSuccess)
            {
                return StatusCode(StatusCodes.Status201Created, new
                {
                    Message = "Order created successfully",
                    OrderId = createdOrder.Value
                });
            }

            var error = createdOrder.Error;

            return error.Type switch
            {
                ErrorType.Validation => BadRequest(new { error.Code, error.Message }),
                ErrorType.NotFound => NotFound(new { error.Code, error.Message }),
                ErrorType.Conflict => Conflict(new { error.Code, error.Message }),
                _ => StatusCode(500)
            };
            }
        [Auditable("CancelOrder")]
        [HttpPatch]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public async Task<IActionResult> CancelOrder(int orderId, [FromBody] CancelOrder order, CancellationToken cancellationToken)
        {
            if (!await CanAccessOrderAsync(orderId, cancellationToken))
            {
                return NotFound();
            }
            var cancelledOrder = await orderServices.CancelOrder(orderId, order, cancellationToken);
            if (cancelledOrder.IsSuccess)
            {
                return Ok(new
                {
                    Message = "Order cancelled successfully",
                    OrderId = cancelledOrder.Value
                });
            }

            var error = cancelledOrder.Error;

            return error.Type switch
            {
                ErrorType.Validation => BadRequest(new
                {
                    error.Code,
                    error.Message
                }),

                ErrorType.NotFound => NotFound(new
                {
                    error.Code,
                    error.Message
                }),

                ErrorType.Conflict => Conflict(new
                {
                    error.Code,
                    error.Message
                }),

                _ => StatusCode(500)
            };
        }

        private async Task<bool> CanAccessOrderAsync(int orderId,CancellationToken cancellationToken)
        {
            if (User.Identity?.IsAuthenticated != true)
            {
                return false;
            }

            if (User.IsInRole(UserRoles.Admin))
            {
                return true;
            }

            var userId = User.FindFirstValue("sub");

            if (!int.TryParse(userId, out var currentUserId))
            {
                return false;
            }
            return await database.Orders.AsNoTracking().AnyAsync(o => o.OrderId == orderId &&o.Customer.UserId == currentUserId,cancellationToken);
        }
    }
}
