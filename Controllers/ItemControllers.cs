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
        [HttpGet("notOptimizedGetAll")]
        public async Task<ActionResult<List<ItemDto>>> GetAll2([FromQuery] ItemFilter filter) => Ok(await _itemServices.GetAll2(Id,filter,Language) , filter.PageNumber , filter.PageSize);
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

        [Authorize]
        [HttpPost]
        public async Task<ActionResult<Item>> Create([FromBody] ItemForm itemForm) => Ok(await _itemServices.Create(itemForm,Language,Id));
        [Authorize]
        [HttpPost("CreateMultipleItems")]
        public async Task<ActionResult<Item>> CreateMultipleItems([FromBody] List<ItemForm> itemForms)
        {
            foreach (var itemform in itemForms)
            {
                await _itemServices.Create(itemform,Language,Id);
            }

            return Ok();
        }

        [Authorize]
        [HttpPut("{id}")]
        public async Task<ActionResult<Item>> Update([FromBody] ItemUpdate itemUpdate, Guid id) => Ok(await _itemServices.Update(id , itemUpdate,Language));

        
        //[HttpDelete("{id}")]
       // public async Task<ActionResult<Item>> Delete(Guid id) =>  Ok( await _itemServices.Delete(id,Language));
       [Authorize]
       [HttpPost("AddOrRemoveItemTowihslist/{itemId}")]
        
        public async Task<ActionResult<Wishlist>> AddOrRemoveItemToWishlist(Guid itemId) =>  Ok( await _itemServices.AddOrRemoveItemToLiked(itemId,Id,Language));
        [Authorize]
        [HttpGet("GetMYWishlist")]
      
        public async Task<ActionResult<Wishlist>> GetMyWishlist() => Ok(await _itemServices.GetMyLikedItems(Id,Language));
        [Authorize]
        [HttpPost("AddSaleToItem")]
    
        public async Task<ActionResult<Item>> AddSaleToItem([FromBody] SaleForm saleForm) => Ok(await _itemServices.AddSaleToItem(saleForm.ItemId , saleForm.SalePrice , saleForm.StartDate , saleForm.EndDate,Language));
        [Authorize]
        [HttpPut("EndCurrentSale{itemid}")]
        public async Task<ActionResult<Item>> EndSale(Guid itemid) => Ok(await _itemServices.EndSale(itemid,Language));
        [AllowAnonymous]
        [HttpGet("GetAllReviews")]
        public async Task<ActionResult<List<ReviewDto>>> GetAllReviews([FromQuery] ReviewFilter filter) => Ok(await _reviewServices.GetAll(filter,Language) , filter.PageNumber , filter.PageSize);
        [AllowAnonymous]
        [HttpGet("GetReview{id}")]
        public async Task<ActionResult<ReviewDto>> GetReviewById(Guid id) => Ok(await _reviewServices.GetById(id,Language));

        [Authorize]
        [HttpPost("CreateReview")]
        public async Task<ActionResult<Review>> CreateReview([FromBody] ReviewForm reviewForm) => Ok(await _reviewServices.Create(reviewForm,Id,Language));

        [Authorize]
        [HttpPut("UpdateReview{id}")]
        public async Task<ActionResult<Review>> UpdateReview([FromBody] ReviewUpdate reviewUpdate, Guid id) => Ok(await _reviewServices.Update(id , reviewUpdate,Id,Language));

        [Authorize]
        [HttpDelete("DeleteReview{id}")]
        public async Task<ActionResult<Review>> DeleteReview(Guid id) =>  Ok( await _reviewServices.Delete(id,Language));
        
        [Authorize]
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
