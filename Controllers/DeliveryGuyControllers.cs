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
    public class DeliveryGuysController : BaseController
    {
        private readonly IDeliveryGuyServices _deliveryguyServices;

        public DeliveryGuysController(IDeliveryGuyServices deliveryguyServices)
        {
            _deliveryguyServices = deliveryguyServices;
        }

        [Authorize]
        [HttpGet]
        public async Task<ActionResult<List<DeliveryGuyDto>>> GetAll([FromQuery] DeliveryGuyFilter filter) => Ok(await _deliveryguyServices.GetAll(filter) , filter.PageNumber , filter.PageSize);

        [Authorize]
        [HttpPost]
        public async Task<ActionResult<DeliveryGuy>> Create([FromBody] DeliveryGuyForm deliveryguyForm) => Ok(await _deliveryguyServices.Create(deliveryguyForm,Language));

        [Authorize]
        [HttpPut("{id}")]
        public async Task<ActionResult<DeliveryGuy>> Update([FromBody] DeliveryGuyUpdate deliveryguyUpdate, Guid id) => Ok(await _deliveryguyServices.Update(id , deliveryguyUpdate,Language));

        [Authorize]
        [HttpDelete("{id}")]
        public async Task<ActionResult<DeliveryGuy>> Delete(Guid id) =>  Ok( await _deliveryguyServices.Delete(id,Language));
        [Authorize]
        [HttpGet("{id}")]
        public async Task<ActionResult<DeliveryGuyDto>> GetById(Guid id) =>
            Ok(await _deliveryguyServices.GetById(id, Language));

    }
}
