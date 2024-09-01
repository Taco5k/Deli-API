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

    public class NewsController : BaseController
    {
        private readonly INewsServices _newsServices;

        public NewsController(INewsServices newsServices)
        {
            _newsServices = newsServices;
        }

        [AllowAnonymous]
        [HttpGet]
        public async Task<ActionResult<List<NewsDto>>> GetAll([FromQuery] NewsFilter filter) => Ok(await _newsServices.GetAll(filter,Language) , filter.PageNumber , filter.PageSize);
        [AllowAnonymous]
        [HttpGet("{id}")]
        public async Task<ActionResult<Entities.News>> GetById(Guid id) => Ok(await _newsServices.GetById(id,Language));
        [Authorize]
        [HttpPost]
        public async Task<ActionResult<Entities.News>> Create([FromBody] NewsForm newsForm) => Ok(await _newsServices.Create(newsForm,Language));

        
        [Authorize]
        [HttpPut("{id}")]
        public async Task<ActionResult<Entities.News>> Update([FromBody] NewsUpdate newsUpdate, Guid id) => Ok(await _newsServices.Update(id , newsUpdate,Language));

        [Authorize]
        [HttpDelete("{id}")]
        public async Task<ActionResult<Entities.News>> Delete(Guid id) =>  Ok( await _newsServices.Delete(id,Language));
        
    }
}
