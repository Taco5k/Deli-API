using Deli.Helpers;
using Deli.Properties;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using Deli.DATA.DTOs;
using Deli.Entities;
using Deli.Services;

namespace Deli.Controllers
{ [ServiceFilter(typeof(AuthorizeActionFilter))]
    public class TestmonialsController : BaseController
    {
        private readonly ITestmonialsServices _testmonialsServices;

        public TestmonialsController(ITestmonialsServices testmonialsServices)
        {
            _testmonialsServices = testmonialsServices;
        }

        [AllowAnonymous]
        [HttpGet]
        public async Task<ActionResult<List<TestmonialsDto>>> GetAll([FromQuery] TestmonialsFilter filter) => Ok(await _testmonialsServices.GetAll(filter,Language) , filter.PageNumber , filter.PageSize);
        [AllowAnonymous]
        [HttpGet("{id}")]
        public async Task<ActionResult<TestmonialsDto>> GetById([FromQuery] Guid id) => Ok(await _testmonialsServices.GetById(id,Language));

        [Authorize]
        [HttpPost]
        public async Task<ActionResult<Testmonials>> Create([FromBody] TestmonialsForm testmonialsForm) => Ok(await _testmonialsServices.Create(testmonialsForm,Language));

        [Authorize]
        [HttpPut("{id}")]
        public async Task<ActionResult<Testmonials>> Update([FromBody] TestmonialsUpdate testmonialsUpdate, Guid id) => Ok(await _testmonialsServices.Update(id , testmonialsUpdate,Language));

        [Authorize]
        [HttpDelete("{id}")]
        public async Task<ActionResult<Testmonials>> Delete(Guid id) =>  Ok( await _testmonialsServices.Delete(id,Language));
        
        
    }
}
