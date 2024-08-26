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

        
        [HttpGet]
        public async Task<ActionResult<List<CashierCustomerDto>>> GetAll([FromQuery] CashierCustomerFilter filter) => Ok(await _cashiercustomerServices.GetAll(filter) , filter.PageNumber , filter.PageSize);

        
        [HttpPost]
        public async Task<ActionResult<CashierCustomer>> Create([FromBody] CashierCustomerForm cashiercustomerForm) => Ok(await _cashiercustomerServices.Create(cashiercustomerForm));

        
        [HttpPut("{id}")]
        public async Task<ActionResult<CashierCustomer>> Update([FromBody] CashierCustomerUpdate cashiercustomerUpdate, Guid id) => Ok(await _cashiercustomerServices.Update(id , cashiercustomerUpdate,Language));

        
        [HttpDelete("{id}")]
        public async Task<ActionResult<CashierCustomer>> Delete(Guid id) =>  Ok( await _cashiercustomerServices.Delete(id,Language));
        [HttpGet("{id}")]
        public async Task<ActionResult<CashierCustomerDto>> Get(Guid id) => Ok(await _cashiercustomerServices.Get(id,Language));
        
    }
}
