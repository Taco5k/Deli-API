using Deli.Helpers;
using Deli.Properties;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using Deli.DATA.DTOs;
using Deli.DATA.DTOs.Item;
using Deli.Entities;
using Deli.Services;

namespace Deli.Controllers
{
    [ServiceFilter(typeof(AuthorizeActionFilter))]
  
    
    public class ItemsController : BaseController
    {
        private readonly IItemServices _itemServices;
        private readonly IReviewServices _reviewServices;
        private readonly ICategoryServices _categoryServices;

        public ItemsController(IItemServices itemServices, IReviewServices reviewServices,ICategoryServices categoryServices)
        {
            _itemServices = itemServices;
            _reviewServices = reviewServices;
            _categoryServices = categoryServices;
            
        }
        [AllowAnonymous]
        [HttpGet]
        public async Task<ActionResult<List<ItemDto>>> GetAll([FromQuery] ItemFilter filter) => Ok(await _itemServices.GetAll(Id,filter,Language) , filter.PageNumber , filter.PageSize);
        [AllowAnonymous]
        [HttpGet("Search")]
        public async Task<ActionResult> Search([FromQuery]  int PageNumber , int PageSize,[FromQuery] bool? IsActive ,string Keyword="",[FromQuery]bool IsCategory=false)
        {
            if (IsCategory)
            {
               var filter = new CategoryFilter
               {
                   Name = Keyword,
                   PageNumber = PageNumber,
                   PageSize = PageSize
               };
                return Ok(await _categoryServices.GetAll(filter,Language),filter.PageNumber,filter.PageSize);
            }
            var itemFilter = new ItemFilter
            {
                Name = Keyword,
                IsActive = IsActive,
                PageNumber = PageNumber,
                PageSize = PageSize
            };
            return Ok(await _itemServices.GetAll(Id,itemFilter,Language),itemFilter.PageNumber,itemFilter.PageSize);
        }
        [AllowAnonymous]
        [HttpGet("{id}")]
        public async Task<ActionResult<ItemDto>> GetById(Guid id) => Ok(await _itemServices.GetById(Id,id,Language));

        
        [HttpPost]
        public async Task<ActionResult<item>> Create([FromBody] ItemForm itemForm) => Ok(await _itemServices.Create(itemForm,Language,Id));

        [HttpPost("CreateMultipleItems")]
        public async Task<ActionResult<item>> CreateMultipleItems([FromBody] List<ItemForm> itemForms)
        {
            foreach (var itemform in itemForms)
            {
                await _itemServices.Create(itemform,Language,Id);
            }

            return Ok();
        }

        
        [HttpPut("{id}")]
        public async Task<ActionResult<item>> Update([FromBody] ItemUpdate itemUpdate, Guid id) => Ok(await _itemServices.Update(id , itemUpdate,Language));

        
        //[HttpDelete("{id}")]
       // public async Task<ActionResult<Item>> Delete(Guid id) =>  Ok( await _itemServices.Delete(id,Language));
        [HttpPost("AddOrRemoveItemTowihslist/{itemId}")]
        [Authorize]
        public async Task<ActionResult<Wishlist>> AddOrRemoveItemToWishlist(Guid itemId) =>  Ok( await _itemServices.AddOrRemoveItemToLiked(itemId,Id,Language));
       
        [HttpGet("GetMYWishlist")]
        [Authorize]
        public async Task<ActionResult<Wishlist>> GetMyWishlist() => Ok(await _itemServices.GetMyLikedItems(Id,Language));
        
        [HttpPost("AddSaleToItem")]
        [Authorize]
        public async Task<ActionResult<item>> AddSaleToItem([FromBody] SaleForm saleForm) => Ok(await _itemServices.AddSaleToItem(saleForm.ItemId , saleForm.SalePrice , saleForm.StartDate , saleForm.EndDate,Language));
      
        [HttpPut("EndCurrentSale{itemid}")]
        public async Task<ActionResult<item>> EndSale(Guid itemid) => Ok(await _itemServices.EndSale(itemid,Language));
        [HttpDelete("DeleteScheduledSale{id}")]
        public async Task<ActionResult<item>> DeleteScheduledSale(Guid id) => Ok(await _itemServices.DeleteScheduledSale(id,Language));
        [AllowAnonymous]
        [HttpGet("GetAllReviews")]
        public async Task<ActionResult<List<ReviewDto>>> GetAllReviews([FromQuery] ReviewFilter filter) => Ok(await _reviewServices.GetAll(filter,Language) , filter.PageNumber , filter.PageSize);
        [AllowAnonymous]
        [HttpGet("GetReview{id}")]
        public async Task<ActionResult<ReviewDto>> GetReviewById(Guid id) => Ok(await _reviewServices.GetById(id,Language));

        
        [HttpPost("CreateReview")]
        public async Task<ActionResult<Review>> CreateReview([FromBody] ReviewForm reviewForm) => Ok(await _reviewServices.Create(reviewForm,Id,Language));

        
        [HttpPut("UpdateReview{id}")]
        public async Task<ActionResult<Review>> UpdateReview([FromBody] ReviewUpdate reviewUpdate, Guid id) => Ok(await _reviewServices.Update(id , reviewUpdate,Id,Language));

        
        [HttpDelete("DeleteReview{id}")]
        public async Task<ActionResult<Review>> DeleteReview(Guid id) =>  Ok( await _reviewServices.Delete(id,Language));
        
        
        [HttpGet("GetAllSoldItems")]
        public async Task<ActionResult<List<ItemDto>>>GetAllSoldItems([FromQuery] OrderStatisticsFilter filter) => Ok(await _itemServices.GetAllSoldItems(filter,Language));
        [AllowAnonymous]
        [HttpGet("GetPriceRange")]
        public async Task<ActionResult> GetPriceRange() => Ok(await _itemServices.GetPriceRange(Language));
        [AllowAnonymous]
        [HttpGet("ItemsYouMayLike")]
        public async Task<ActionResult<List<ItemDto>>> ItemsYouMayLike([FromQuery]BaseFilter filter) => Ok(await _itemServices.ItemsYouMayLike(filter,Language));
    }
}
