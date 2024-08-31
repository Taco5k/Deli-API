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

        
        [HttpGet]
        public async Task<ActionResult<List<OrderDto>>> GetAll([FromQuery] OrderFilter filter) => Ok(await _orderServices.GetAll(filter,Id,Language) , filter.PageNumber , filter.PageSize);
        
        [HttpGet("{id}")]
        public async Task<ActionResult<OrderDto>> GetById(Guid id) => Ok(await _orderServices.GetById(id,Language));
        
        [HttpPost]
        public async Task<ActionResult<Order>> Create([FromBody] OrderForm form)
        {
            form.UserId = Id;
            return Ok(await _orderServices.Create(form,Language));  
        } 

        
       /* [HttpPut("{id}")]
        public async Task<ActionResult<Order>> Update([FromBody] OrderUpdate orderUpdate, Guid id) => Ok(await _orderServices.Update(id , orderUpdate,Language));*/
        [HttpDelete("{id}")]
        public async Task<ActionResult<Order>> Delete(Guid id) =>  Ok( await _orderServices.Delete(id,Language));
        [HttpPut("ChangeStatus/{id}")]
        public async Task<ActionResult<string>> ChangeStatus(Guid id, [FromBody] OrderStatusForm orderStatusForm)
        {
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
                case OrderStatus.Shipped:
                    return Ok(await _orderServices.Shipped(id, Id, Language,orderStatusForm.DeliveryId));
                default:
                    return BadRequest("Invalid status");
            }
        }
        
        [HttpPut("Rating/{id}")]
        public async Task<ActionResult<string>> Rating(Guid id, [FromBody] RatingOrderForm ratingOrderForm) => Ok(await _orderServices.Rating(id, Id, ratingOrderForm,Language));
        [HttpGet("GetDeliveryPrice{AddressId}")]
        public async Task<ActionResult<decimal>> GetDeliveryPrice(Guid AddressId) => Ok(await _orderServices.CalculateDeliveryPrice(Id,AddressId,Language,null));
        [HttpGet("CheckCoupon{CouponCode}")]
        public async Task<ActionResult> CheckCoupon(string CouponCode) => Ok(await _orderServices.CheckCouponBeforeOrder(CouponCode,Id,Language));
        [HttpGet("MyOrders")]
        public async Task<ActionResult<List<OrderDto>>> GetMyOrders([FromQuery] MyOrderFilter filter) => Ok(await _orderServices.GetMyOrders(filter,Id,Language), filter.PageNumber, filter.PageSize);
        
        [HttpGet("Statistics")]
        public async Task<ActionResult<OrderStatisticsDto>> GetStatistics([FromQuery] OrderStatisticsFilter filter) => Ok(await _orderServices.GetOrderStatistics(filter,Language));
        
            
        [HttpGet("CreateFinancialReport")]
        public async Task<ActionResult<string>> CreateFinancialReport([FromQuery] OrderStatisticsFilter filter) => Ok(await _orderServices.CreateFinancialReport());
        
        [HttpPost("CreateByCashier")]
        public async Task<ActionResult<OrderDto>> CreateByCashier([FromBody] CashierOrderFormDto form) =>
            Ok(await _orderServices.CreateOrderByCashier(form, Id, Language));
        [HttpPut("PayCashierOrder/{id}")]
        public async Task<ActionResult<OrderDto>> UpdateOrder(Guid id,[FromQuery] decimal price ) => Ok(await _orderServices.PayCashierOrder(id, price, Id, Language));
        [HttpGet("GetCashierOrderLogs/{id}")]
        public async Task<ActionResult<List<CashierOrderLogDto>>> GetCashierOrderLogs(Guid id) => Ok(await _orderServices.GetCashierOrderLog(id, Language));
        
    }
}
