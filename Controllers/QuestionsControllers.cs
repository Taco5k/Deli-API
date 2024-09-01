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
    public class QuestionsController : BaseController
    {
        private readonly IContactUsServices _contactUsServices;

        public QuestionsController(IContactUsServices contactUsServices)
        {
            _contactUsServices = contactUsServices;
        }

        [AllowAnonymous]
        [HttpGet]
        public async Task<ActionResult<List<QuestionsDto>>> GetAll([FromQuery] QuestionsFilter filter) => Ok(await _contactUsServices.GetAll(filter,Language) , filter.PageNumber , filter.PageSize);

        [Authorize]
        [HttpPost]
        public async Task<ActionResult<Questions>> Create([FromBody] QuestionsForm questionsForm) => Ok(await _contactUsServices.Create(questionsForm,Language));

        [Authorize]
        [HttpPut("{id}")]
        public async Task<ActionResult<Questions>> Update([FromBody] QuestionsUpdate questionsUpdate, Guid id) => Ok(await _contactUsServices.Update(id , questionsUpdate,Language));

        [Authorize]
        [HttpDelete("{id}")]
        public async Task<ActionResult<Questions>> Delete(Guid id) =>  Ok( await _contactUsServices.Delete(id,Language));
        
    }
}
