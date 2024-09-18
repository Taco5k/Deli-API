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
    public class WalletsController : BaseController
    {
        private readonly IWalletServices _walletServices;

        public WalletsController(IWalletServices walletServices)
        {
            _walletServices = walletServices;
        }

        
        [HttpGet]
        public async Task<ActionResult<List<WalletDto>>> GetAll([FromQuery] WalletFilter filter) => Ok(await _walletServices.GetAll(filter) , filter.PageNumber , filter.PageSize);

        
        [HttpPost]
        public async Task<ActionResult<Wallet>> Create([FromBody] WalletForm walletForm) => Ok(await _walletServices.Create(walletForm));

        
        [HttpPut("{id}")]
        public async Task<ActionResult<Wallet>> Update([FromBody] WalletUpdate walletUpdate, Guid id) => Ok(await _walletServices.Update(id , walletUpdate));

        
        [HttpDelete("{id}")]
        public async Task<ActionResult<Wallet>> Delete(Guid id) =>  Ok( await _walletServices.Delete(id));
        
    }
}
