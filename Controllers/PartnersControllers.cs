using Deli.Helpers;
using Deli.Properties;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Deli.Entities;
using System.Threading.Tasks;
using Deli.DATA.DTOs;
using Deli.Services;

namespace Deli.Controllers
{
    [ServiceFilter(typeof(AuthorizeActionFilter))]
    public class PartnersController : BaseController
    {
        private readonly IPartnersServices _partnersServices;

        public PartnersController(IPartnersServices partnersServices)
        {
            _partnersServices = partnersServices;
        }

        [AllowAnonymous]
        [HttpGet]
        public async Task<ActionResult<List<PartnersDto>>> GetAll([FromQuery] PartnersFilter filter) => Ok(await _partnersServices.GetAll(filter) , filter.PageNumber , filter.PageSize);
        [AllowAnonymous]
        [HttpGet("{id}")]
        public async Task<ActionResult<PartnersDto>> GetById(Guid id) => Ok(await _partnersServices.GetById(id,Language));

        [Authorize]
        [HttpPost]
        public async Task<ActionResult<Partners>> Create([FromBody] PartnersForm partnersForm) => Ok(await _partnersServices.Create(partnersForm,Language));

        [Authorize]
        [HttpPut("{id}")]
        public async Task<ActionResult<Partners>> Update([FromBody] PartnersUpdate partnersUpdate, Guid id) => Ok(await _partnersServices.Update(id , partnersUpdate,Language));

        [Authorize]
        [HttpDelete("{id}")]
        public async Task<ActionResult<Partners>> Delete(Guid id) =>  Ok( await _partnersServices.Delete(id,Language));
        
        
    }
}
