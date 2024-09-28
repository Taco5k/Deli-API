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

    public class AppsettingsController : BaseController
    {
        
        private readonly IAppSettingsServices _appSettingServices;

        public AppsettingsController(IAppSettingsServices appSettingServices)
        {
            _appSettingServices = appSettingServices;
        }
        
        [Authorize]
        [HttpPut("{id}")]
        public async Task<ActionResult> Update([FromBody] AppsettingsUpdate appsettingUpdate, Guid id) 
        { 
            return Ok(await _appSettingServices.Update(id, appsettingUpdate,Language)); 
        }  
        [AllowAnonymous]
        [HttpGet("GetMyAppSetting")]
        public async Task<ActionResult> GetMyAppSetting() => Ok(await _appSettingServices.GetMyAppSetting(Language));
        [HttpGet("OrdersLockStatus")]
        public async Task<ActionResult> GetOrdersLockStatus() => Ok(await _appSettingServices.GetOrdersLockStatus(Language));
        [HttpPut("LockUnlockOrders")]
        public async Task<ActionResult> LockUnlockOrders() => Ok(await _appSettingServices.LockUnlockOrders(Language));
    }
}
