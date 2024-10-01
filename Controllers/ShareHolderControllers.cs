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
    public class ShareHoldersController : BaseController
    {
        private readonly IShareHolderServices _shareholderServices;

        public ShareHoldersController(IShareHolderServices shareholderServices)
        {
            _shareholderServices = shareholderServices;
        }

        
        [HttpGet]
        public async Task<ActionResult<List<ShareHolderDto>>> GetAll([FromQuery] ShareHolderFilter filter) => Ok(await _shareholderServices.GetAll(filter) , filter.PageNumber , filter.PageSize);

        
        [HttpPost]
        public async Task<ActionResult<ShareHolder>> Create([FromBody] ShareHolderForm shareholderForm) => Ok(await _shareholderServices.Create(shareholderForm,Language));

        
        [HttpPut("{id}")]
        public async Task<ActionResult<ShareHolder>> Update([FromBody] ShareHolderUpdate shareholderUpdate, Guid id) => Ok(await _shareholderServices.Update(id , shareholderUpdate,Language));

        
        [HttpDelete("{id}")]
        public async Task<ActionResult<ShareHolder>> Delete(Guid id) =>  Ok( await _shareholderServices.Delete(id,Language));

        [HttpGet("{id}")]
        public async Task<ActionResult<ShareHolderDto>> GetById(Guid id) =>
            Ok(await _shareholderServices.GetById(id, Language));

    }
}
