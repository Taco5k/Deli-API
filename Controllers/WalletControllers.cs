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
    public class WalletsController : BaseController
    {
        private readonly IWalletServices _walletServices;

        public WalletsController(IWalletServices walletServices)
        {
            _walletServices = walletServices;
        }

        
        [HttpGet]
        public async Task<ActionResult<List<WalletDto>>> GetAll([FromQuery] WalletFilter filter) => Ok(await _walletServices.GetAll(filter,Language) , filter.PageNumber , filter.PageSize);

        
        [HttpPost]
        public async Task<ActionResult<Wallet>> Create([FromBody] WalletForm walletForm) => Ok(await _walletServices.Create(walletForm, Language));
        
        [HttpDelete("{id}")]
        public async Task<ActionResult<Wallet>> Delete(Guid id) =>  Ok( await _walletServices.Delete(id, Language));
        [HttpGet("{id}")]
        public async Task<ActionResult<Wallet>> GetById(Guid id) => Ok(await _walletServices.GetById(id, Language));
        [HttpGet("MyWallet")]
        public async Task<ActionResult<Wallet>> GetMyWallet() => Ok(await _walletServices.GetMyWallet(Id, Language));
        
    }
}
