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

    public class GovernoratesController : BaseController
    {
        private readonly IGovernorateServices _governorateServices;

        public GovernoratesController(IGovernorateServices governorateServices)
        {
            _governorateServices = governorateServices;
        }

        [AllowAnonymous]
        [HttpGet]
        public async Task<ActionResult<List<GovernorateDto>>> GetAll([FromQuery] GovernorateFilter filter) => Ok(await _governorateServices.GetAll(filter,Language) , filter.PageNumber , filter.PageSize);

        [Authorize]
        [HttpPost]
        public async Task<ActionResult<Governorate>> Create([FromBody] GovernorateForm governorateForm) => Ok(await _governorateServices.Create(governorateForm,Language));
        
        [AllowAnonymous]
        [ HttpGet("{id}")]
        public async Task<ActionResult<GovernorateDto>> GetById(Guid id) => Ok(await _governorateServices.GetById(id,Language));
        [Authorize]
        [HttpPut("{id}")]
        public async Task<ActionResult<Governorate>> Update([FromBody] GovernorateUpdate governorateUpdate, Guid id) => Ok(await _governorateServices.Update(id , governorateUpdate,Language));

        [Authorize]
        [HttpDelete("{id}")]
        public async Task<ActionResult<Governorate>> Delete(Guid id) =>  Ok( await _governorateServices.Delete(id,Language));
        /*[HttpPut]
        public async Task<ActionResult<DeliveryPrice>> ChangeDeliveryPrice([FromBody] DeliveryPriceForm deliveryPrice) => Ok(await _governorateServices.ChangeDeliveryPrice(deliveryPrice,Language));*/
        
    }
}
