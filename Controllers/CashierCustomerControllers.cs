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
    public class CashierCustomersController : BaseController
    {
        private readonly ICashierCustomerServices _cashiercustomerServices;

        public CashierCustomersController(ICashierCustomerServices cashiercustomerServices)
        {
            _cashiercustomerServices = cashiercustomerServices;
        }

        [Authorize]
        [HttpGet]
        public async Task<ActionResult<List<CashierCustomerDto>>> GetAll([FromQuery] CashierCustomerFilter filter) => Ok(await _cashiercustomerServices.GetAll(filter) , filter.PageNumber , filter.PageSize);

        [Authorize]
        [HttpPost]
        public async Task<ActionResult<CashierCustomer>> Create([FromBody] CashierCustomerForm cashiercustomerForm) => Ok(await _cashiercustomerServices.Create(cashiercustomerForm));

        [Authorize]
        [HttpPut("{id}")]
        public async Task<ActionResult<CashierCustomer>> Update([FromBody] CashierCustomerUpdate cashiercustomerUpdate, Guid id) => Ok(await _cashiercustomerServices.Update(id , cashiercustomerUpdate,Language));

        [Authorize]
        [HttpDelete("{id}")]
        public async Task<ActionResult<CashierCustomer>> Delete(Guid id) =>  Ok( await _cashiercustomerServices.Delete(id,Language));
        [Authorize]
        [HttpGet("{id}")]
        public async Task<ActionResult<CashierCustomerDto>> Get(Guid id) => Ok(await _cashiercustomerServices.Get(id,Language));
        
    }
}
