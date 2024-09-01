using Deli.Helpers;
using Deli.Properties;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using Deli.DATA.DTOs;
using Deli.Entities;
using Deli.Services;
using Tweetinvi.Models;

namespace Deli.Controllers
{[ServiceFilter(typeof(AuthorizeActionFilter))]
    public class TransfersController : BaseController
    {
        private readonly ITransferServices _transferServices;

        public TransfersController(ITransferServices transferServices)
        {
            _transferServices = transferServices;
        }

        [Authorize]
        [HttpGet]
        public async Task<ActionResult<List<TransferDto>>> GetAll([FromQuery] TransferFilter filter) =>
            Ok(await _transferServices.GetAll(filter,Language), filter.PageNumber, filter.PageSize);

        [Authorize]
        [HttpPost("CreateTransferRequest")]
        public async Task<ActionResult<Transfer>> Create([FromBody] TransferForm transferForm) =>
            Ok(await _transferServices.Create(transferForm, Id, Language));
        [Authorize]
        [HttpPut("ChangeStatus{id}")]
        public async Task<ActionResult<Transfer>> ChangeStatus([FromBody] TransferAcceptForm? form,
            TransferStatus status, Guid id)
        {
            if (form != null)
            {
                if ((form.ItemOrders != null || form.FromInventoryId != null) && status != TransferStatus.Approved)
                    return
                        BadRequest(new
                            { error = "ItemOrders and FromInventoryId should be empty unless the status is approved" });
                if (form.DeliveryGuyId != null && status != TransferStatus.Delivering)
                    return BadRequest(new { error = "DeliveryGuyId should be empty unless the status is delivering" });
            }

            switch (status)
            {             
                case TransferStatus.Approved:
                    return Ok(await _transferServices.ApproveTransfer(id, form, Language));
                case TransferStatus.Rejected:
                    return Ok(await _transferServices.RejectTransfer(id, Language));
                case TransferStatus.Cancelled:
                    return Ok(await _transferServices.CancelTransfer(id, Language, Id));
                case TransferStatus.Delivering:
                    return Ok(await _transferServices.DeliverTransfer(id, Language,Id,(Guid)form.DeliveryGuyId ));
                case TransferStatus.Completed:
                    return Ok(await _transferServices.CompleteTransfer(id, Language, Id));
                default:
                    return BadRequest(new { error = "Invalid state" });
            }
        }
        [Authorize]
        [HttpPut("TransferOrder/{orderId}/{toInventoryId}")]
        public async Task<ActionResult<OrderDto>> TransferOrder(Guid orderId,Guid toInventoryId)
        => Ok(await _transferServices.TransferOrder(orderId,toInventoryId,Language));
        
    }




}

