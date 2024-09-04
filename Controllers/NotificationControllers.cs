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
    public class NotificationsController : BaseController
    {
        private readonly INotificationServices _notificationServices;

        public NotificationsController(INotificationServices notificationServices)
        {
            _notificationServices = notificationServices;
        }

        [Authorize]
        [HttpGet]
        public async Task<ActionResult<List<NotificationDto>>> GetAll([FromQuery] NotificationFilter filter) => Ok(await _notificationServices.GetAll(filter,Id) , filter.PageNumber , filter.PageSize);

        
        [Authorize]
        [HttpPost("{NotifyFor}")]
        public async Task<ActionResult<Notification>> Create([FromBody] NotificationForm notificationForm,UserType NotifyFor=UserType.USER) => Ok(await _notificationServices.Create(notificationForm,NotifyFor));
        
        [Authorize]
        [HttpGet("GetAllSentEmails")]
        public async Task<ActionResult<List<EmailDto>> > GetAllSentEmails([FromQuery] EmailFilter filter) => Ok(await _notificationServices.GetAllSentEmails(filter), filter.PageNumber, filter.PageSize);
        [Authorize]
        [HttpPost("SendNotifcationForAspecficUser/{userId}/{NotifyFor}")]
        public async Task<ActionResult<Notification>> SendNotifcationForAspecficUser([FromBody] NotificationForm notificationForm, Guid userId) => Ok(await _notificationServices.SendNotifcationForAspecficUser(notificationForm, userId));
        
       
        
    }
}
