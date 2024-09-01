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

    public class InventorysController : BaseController
    {
        private readonly IInventoryServices _inventoryServices;
        private readonly IItemServices _itemServices;

        public InventorysController(IInventoryServices inventoryServices, IItemServices itemServices)
        {
            _inventoryServices = inventoryServices;
            _itemServices = itemServices;
        }
        [Authorize]
      [HttpGet("{id}")]
      public async Task<ActionResult<InventoryDto>> GetById( Guid id) => Ok(await _inventoryServices.GetById(id,Language));

        [Authorize]
        [HttpGet]
        public async Task<ActionResult<List<InventoryDto>>> GetAll([FromQuery] InventoryFilter filter) => Ok(await _inventoryServices.GetAll(filter,Language) , filter.PageNumber , filter.PageSize);

        [Authorize]
        [HttpPost]
        public async Task<ActionResult<Inventory>> Create([FromBody] InventoryForm inventoryForm) => Ok(await _inventoryServices.Create(inventoryForm,Language));

        [Authorize]
        [HttpPut("{id}")]
        public async Task<ActionResult<Inventory>> Update([FromBody] InventoryUpdate inventoryUpdate, Guid id) => Ok(await _inventoryServices.Update(id , inventoryUpdate,Language));

        [Authorize]
        [HttpDelete("{id}")]
        public async Task<ActionResult<Inventory>> Delete(Guid id) =>  Ok( await _inventoryServices.Delete(id,Language));
        //[HttpPost("AddExistingItemToInventory")]
       // public async Task<ActionResult<Inventory>> AddItemToInventory([FromBody] AddItemToInventoryForm form) => Ok(await _inventoryServices.AddItemToInventory(form.ItemId,form.Quantity,Language,Id));
       [Authorize]
       [HttpPut("ChangeItemQuantityInsideInventory")]
       public async Task<ActionResult<Inventory>> ChangeItemQuantity([FromBody] AddItemToInventoryForm form) => Ok(await _inventoryServices.ChangeItemQuantity(form.ItemId,form.Quantity,Language,Id));
       [Authorize]
       [HttpDelete("RemoveItemFromInventory")]
        public async Task<ActionResult<Inventory>> RemoveItemFromInventory([FromQuery] Guid ItemId) => Ok(await _inventoryServices.RemoveItemFromInventory(ItemId,Language,Id));
    }
}
