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

    public class PackagesController : BaseController
    {
        private readonly IPackageServices _packageServices;

        public PackagesController(IPackageServices packageServices)
        {
            _packageServices = packageServices;
        }

        [AllowAnonymous]
        [HttpGet]
        public async Task<ActionResult<List<PackageDto>>> GetAll([FromQuery] PackageFilter filter) => Ok(await _packageServices.GetAll(filter,Language,Id) , filter.PageNumber , filter.PageSize);
        [AllowAnonymous]
        [HttpGet("{id}")]
        public async Task<ActionResult<PackageDto>> GetById(Guid id) => Ok(await _packageServices.GetById(id,Language,Id));
        [Authorize]
        [HttpPost]
        public async Task<ActionResult<Package>> Create([FromBody] PackageForm packageForm) => Ok(await _packageServices.Create(packageForm,Language));

        [Authorize]
        [HttpPut("{id}")]
        public async Task<ActionResult<Package>> Update([FromBody] PackageUpdate packageUpdate, Guid id) => Ok(await _packageServices.Update(id , packageUpdate,Language));

        [Authorize]
        [HttpDelete("{id}")]
        public async Task<ActionResult<Package>> Delete(Guid id) =>  Ok( await _packageServices.Delete(id,Language));
        [Authorize]
        [HttpPut("{id}/deactivate")]
       
        public async Task<ActionResult<Package>> DeActivate(Guid id) => Ok(await _packageServices.DeActivate(id,Language));
        [Authorize]
        [HttpPut("{id}/reactivate")]
        public async Task<ActionResult<Package>> ReActivate(Guid id,DateTime startDate, DateTime endDate) => Ok(await _packageServices.ReActivate(id,Language,startDate,endDate));
    }
}