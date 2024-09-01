using Microsoft.AspNetCore.Mvc;

using Deli.DATA.DTOs;
using Deli.DATA.DTOs.CashierOrderLog;
using Deli.Entities;
using Deli.Helpers;
using Deli.Services;
using Microsoft.AspNetCore.Authorization;

namespace Deli.Controllers
{
    [ServiceFilter(typeof(AuthorizeActionFilter))]

    public class OrdersController : BaseController
    {
        private readonly IOrderServices _orderServices;

        public OrdersController(IOrderServices orderServices)
        {
            _orderServices = orderServices;
        }

        [Authorize]
        [HttpGet]
        public async Task<ActionResult<List<OrderDto>>> GetAll([FromQuery] OrderFilter filter) => Ok(await _orderServices.GetAll(filter,Id,Language) , filter.PageNumber , filter.PageSize);
        [Authorize]
        [HttpGet("{id}")]
        public async Task<ActionResult<OrderDto>> GetById(Guid id) => Ok(await _orderServices.GetById(id,Language));
        [Authorize]
        [HttpPost]
        public async Task<ActionResult<Order>> Create([FromBody] OrderForm form)
        {
            form.UserId = Id;
            return Ok(await _orderServices.Create(form,Language));  
        } 

        
       /* [HttpPut("{id}")]
        public async Task<ActionResult<Order>> Update([FromBody] OrderUpdate orderUpdate, Guid id) => Ok(await _orderServices.Update(id , orderUpdate,Language));*/
       [Authorize]
       [HttpDelete("{id}")]
        public async Task<ActionResult<Order>> Delete(Guid id) =>  Ok( await _orderServices.Delete(id,Language));
        [Authorize]
        [HttpPut("ChangeStatus/{id}")]
        public async Task<ActionResult<string>> ChangeStatus(Guid id, [FromBody] OrderStatusForm orderStatusForm)
        {   
            if(await _orderServices.CheckForChangeOrderStatusPermission( Id, orderStatusForm.OrderStatus) == false)
                return BadRequest("You don't have permission to change this order status");
            switch (orderStatusForm.OrderStatus)
            {
                case OrderStatus.Pending:
                    return "Cannot change status to pending";
                case OrderStatus.Accepted:
                    return Ok(await _orderServices.Approve(id, Id, Language));
                case OrderStatus.Rejected:
                    return Ok(await _orderServices.Reject(id, Id, Language));
                case OrderStatus.Canceled:
                    return Ok(await _orderServices.Cancel(id, Id, Language));
                case OrderStatus.Delivered:
                    return Ok(await _orderServices.Delivered(id, Id, Language));
                case OrderStatus.PreparingToDeliver:
                    return Ok(await _orderServices.PreparingForDelivery(id, Id, Language,orderStatusForm.DeliveryId));
                case OrderStatus.Delivering:
                    return Ok(await _orderServices.Delivering(id, Id,Language));
                default:
                    return BadRequest("Invalid status");
            }
        }
        [Authorize]
        [HttpPut("Rating/{id}")]
        public async Task<ActionResult<string>> Rating(Guid id, [FromBody] RatingOrderForm ratingOrderForm) => Ok(await _orderServices.Rating(id, Id, ratingOrderForm,Language));
        [Authorize]
        [HttpGet("GetDeliveryPrice{AddressId}")]
        public async Task<ActionResult<decimal>> GetDeliveryPrice(Guid AddressId) => Ok(await _orderServices.CalculateDeliveryPrice(Id,AddressId,Language,null));
        [Authorize]
        [HttpGet("CheckCoupon{CouponCode}")]
        public async Task<ActionResult> CheckCoupon(string CouponCode) => Ok(await _orderServices.CheckCouponBeforeOrder(CouponCode,Id,Language));
        [Authorize]
        [HttpGet("MyOrders")]
        public async Task<ActionResult<List<OrderDto>>> GetMyOrders([FromQuery] MyOrderFilter filter) => Ok(await _orderServices.GetMyOrders(filter,Id,Language), filter.PageNumber, filter.PageSize);
        [Authorize]
        [HttpGet("Statistics")]
        public async Task<ActionResult<OrderStatisticsDto>> GetStatistics([FromQuery] OrderStatisticsFilter filter) => Ok(await _orderServices.GetOrderStatistics(filter,Language));
        
        //     
        // [HttpGet("CreateFinancialReport")]
        // public async Task<ActionResult<string>> CreateFinancialReport([FromQuery] OrderStatisticsFilter filter) => Ok(await _orderServices.CreateFinancialReport());
        [Authorize]
        [HttpPost("CreateByCashier")]
        public async Task<ActionResult<OrderDto>> CreateByCashier([FromBody] CashierOrderFormDto form) =>
            Ok(await _orderServices.CreateOrderByCashier(form, Id, Language));
        [Authorize]
        [HttpPut("PayCashierOrder/{id}")]
        public async Task<ActionResult<OrderDto>> UpdateOrder(Guid id,[FromQuery] decimal price ) => Ok(await _orderServices.PayCashierOrder(id, price, Id, Language));
        [Authorize]
        [HttpGet("GetCashierOrderLogs/{id}")]
        public async Task<ActionResult<List<CashierOrderLogDto>>> GetCashierOrderLogs(Guid id) => Ok(await _orderServices.GetCashierOrderLog(id, Language));
        
    }
}
