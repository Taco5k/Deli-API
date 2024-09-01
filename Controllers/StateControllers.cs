using Deli.Helpers;
using Deli.Properties;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using Deli.DATA.DTOs;
using Deli.Entities;
using Deli.Services;

namespace Deli.Controllers
{[ServiceFilter(typeof(AuthorizeActionFilter))]
    public class StatesController : BaseController
    {
        private readonly IStateServices _stateServices;

        public StatesController(IStateServices stateServices)
        {
            _stateServices = stateServices;
        }

        [AllowAnonymous]
        [HttpGet]
        public async Task<ActionResult<List<StateDto>>> GetAll([FromQuery] StateFilter filter) => Ok(await _stateServices.GetAll(filter,Language) , filter.PageNumber , filter.PageSize);

        [Authorize]
        [HttpPost]
        public async Task<ActionResult<State>> Create([FromBody] StateForm stateForm) => Ok(await _stateServices.Create(stateForm,Language));

        [Authorize]
        [HttpPut("{id}")]
        public async Task<ActionResult<State>> Update([FromBody] StateUpdate stateUpdate, Guid id) => Ok(await _stateServices.Update(id , stateUpdate,Language));

        [Authorize]
        [HttpDelete("{id}")]
        public async Task<ActionResult<State>> Delete(Guid id) =>  Ok( await _stateServices.Delete(id,Language));
        
    }
}
