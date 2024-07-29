using Deli.Helpers;
using Deli.Properties;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using Deli.DATA.DTOs;
using Deli.Entities;
using Deli.Services;

namespace Deli.Controllers
{
    [ServiceFilter(typeof(AuthorizeActionFilter))]
    public class CouponsController : BaseController
    {
        private readonly ICouponServices _couponServices;

        public CouponsController(ICouponServices couponServices)
        {
            _couponServices = couponServices;
        }

        
        [HttpGet]
        public async Task<ActionResult<List<CouponDto>>> GetAll([FromQuery] CouponFilter filter) => Ok(await _couponServices.GetAll(filter,Language) , filter.PageNumber , filter.PageSize);

        
        [HttpPost]
        public async Task<ActionResult<Coupon>> Create([FromBody] CouponForm couponForm) => Ok(await _couponServices.Create(couponForm,Language));

        
        [HttpPut("{id}")]
        public async Task<ActionResult<Coupon>> Update([FromBody] CouponUpdate couponUpdate, Guid id) => Ok(await _couponServices.Update(id , couponUpdate,Language));

        
        [HttpDelete("{id}")]
        public async Task<ActionResult<Coupon>> Delete(Guid id) =>  Ok( await _couponServices.Delete(id,Language));
        [HttpGet("{id}")]
        public async Task<ActionResult<Coupon>> GetById(Guid id) => Ok(await _couponServices.GetById(id,Language));
        [HttpPut("{id}/ActivateOrDeActivate")]
        public async Task<ActionResult<Coupon>> ActivateOrDeActivate(Guid id) => Ok(await _couponServices.ActivateOrDeActivate(id,Language));
        [HttpPut("{couponId}/users")]
        public async Task<ActionResult<Coupon>> AddUsersToSpecialCoupon(Guid couponId, [FromBody] UserIdsForm userIds) => Ok(await _couponServices.AddUsersToSpecialCoupon(couponId, userIds.UserIds,Language));
        [HttpPut("{couponId}/users/remove")]
        public async Task<ActionResult<Coupon>> RemoveUsersFromSpecialCoupon(Guid couponId, [FromBody] UserIdsForm userIds) => Ok(await _couponServices.RemoveUsersFromSpecialCoupon(couponId, userIds.UserIds,Language));
        
        
    }
}