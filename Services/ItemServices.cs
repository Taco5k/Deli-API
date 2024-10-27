
using System.Text.RegularExpressions;
using AutoMapper;
using Deli.DATA;
using Deli.Repository;
using Deli.Services;
using Deli.DATA.DTOs;
using Deli.DATA.DTOs.Cart;
using Deli.DATA.DTOs.Item;
using Deli.Entities;
using Deli.Interface;
using Deli.Utils;
using Microsoft.AspNetCore.Rewrite;
using Microsoft.EntityFrameworkCore;

namespace Deli.Services;


public interface IItemServices
{
Task<(Item? item, string? error)> Create(ItemForm itemForm, string language,Guid id);
Task<(ItemDto? item, string? error)> GetById(Guid userId,Guid id, string language);
Task<(List<ItemDto> items, int? totalCount, string? error)> GetAll(Guid userId,ItemFilter filter, string language);
//Task<(List<ItemDto> items, int? totalCount, string? error)> GetAll2(Guid userId,ItemFilter filter, string language);
 
Task<(ItemDto? item, string? error)> Update(Guid id , ItemUpdate itemUpdate, string language);
Task<(Item? item, string? error)> Delete(Guid id, string language);
Task<(Wishlist? wishlist, string? error)> AddOrRemoveItemToWishlist(Guid itemId,Guid userId, string language);
Task<(ICollection<ItemDto>? items,int? count, string? error)> GetMyWishlist(Guid userId, string language);
Task<(Liked? liked, string? error)> AddOrRemoveItemToLiked(Guid itemId, Guid userId, string language);
Task<(LikedDto likedDto, string? error)> GetMyLikedItems(Guid userId, string language);

Task<(Sale? sale, string? error)> AddSaleToItem(Guid itemId, double salePrice, DateTime startDate, DateTime endDate, string language);
Task<(Sale? sale, string? error)> EndSale(Guid itemid,string language);
Task<(Sale? sale, string? error)> DeleteScheduledSale(Guid saleId, string language);

Task<(List<ItemDto> items, string? error)> GetAllSoldItems(OrderStatisticsFilter filter, string language);
Task<(PriceRangeDto priceRangeDto, string? error)> GetPriceRange(string language);
Task<(List<ItemDto> items, int? totalCount, string? error)> ItemsYouMayLike(BaseFilter filter,Guid? ItemId,Guid? userId, string language);

}

public class ItemServices : IItemServices
{
    private readonly IMapper _mapper;
    private readonly IRepositoryWrapper _repositoryWrapper;
    private readonly DataContext _context;

    public ItemServices(
        IMapper mapper,
        IRepositoryWrapper repositoryWrapper,
        DataContext context
    )
    {
        _mapper = mapper;
        _repositoryWrapper = repositoryWrapper;
        _context = context;
    }
    

    public async Task<(Item? item, string? error)> Create(ItemForm itemForm, string language,Guid id)
    {       var user = await _repositoryWrapper.User.Get(i => i.Id == id);
        if (user == null)
        {
            return (null,
                ErrorResponseException.GenerateLocalizedResponse("User not found", "لم يتم العثور على المستخدم",
                    language));
        }
        var  InventoryId = user.InventoryId;
        var itemExist = await _repositoryWrapper.Item.Get(i => i.RefNumber == itemForm.RefNumber);
        if (itemExist != null)
        {
            return (null,
                ErrorResponseException.GenerateLocalizedResponse("Item already exists", "العنصر موجود بالفعل",
                    language));
        }
        if(itemForm.Quantity==null || itemForm.Quantity<0) itemForm.Quantity = 0;
        var item = _mapper.Map<Item>(itemForm);
            
        var Enhashtags = Regex.Matches(itemForm.Description, @"(?<=#)\w+")
            .Select(m => m.Value)
            .Distinct()
            .ToList();
        var Arhashtags = Regex.Matches(itemForm.ArDescription, @"(?<=#)\w+")
            .Select(m => m.Value)
            .Distinct()
            .ToList();
        List<string> hashtags = new List<string>();
        hashtags.AddRange(Enhashtags);
        hashtags.AddRange(Arhashtags);
        foreach (var hashtag in hashtags)
        {
            var tag = await _repositoryWrapper.Tag.Get(t => t.Name == hashtag);
            if (tag == null)
            {
                var newTag = new Tag { Name = hashtag };
                await _repositoryWrapper.Tag.Add(newTag);
                tag = newTag;
            }

            var itemTag = new ItemTag { ItemId = item.Id, TagId = tag.Id };
            item.ItemTags.Add(itemTag);
        }

        var category = await _repositoryWrapper.Category.Get(c => c.Id == itemForm.CategoryId);
        if (category == null)
            return (null,
                ErrorResponseException.GenerateLocalizedResponse("Category not found", "لم يتم العثور على الفئة",
                    language));
        var curInventory = await _repositoryWrapper.Inventory.Get(i => i.Id == InventoryId);
        if ( curInventory == null)
            return (null,
                ErrorResponseException.GenerateLocalizedResponse("Inventory not found", "لم يتم العثور على المخزن",
                    language));
        
        var result = await _repositoryWrapper.Item.Add(item);
        var inventoryItem = new InventoryItem
        {
            ItemId = item.Id,
            InventoryId =  curInventory.Id,
            AvailableQuantity = itemForm.Quantity,
            GovernorateId =  curInventory.GovernorateId
        };
       // item.InventoryItems.Add(inventoryItem);
        await _repositoryWrapper.InventoryItem.Add(inventoryItem);
        await _repositoryWrapper.Item.Update(item);
        if (result == null)
            return (null,
                ErrorResponseException.GenerateLocalizedResponse("Error in Creating a Item", "خطأ في انشاء العنصر",
                    language));
        var (Inventories, error) = await _repositoryWrapper.Inventory.GetAll(i=>i.Id!= curInventory.Id);
        if (Inventories != null)
        {
            foreach (var Inventory in Inventories)
            {
                 inventoryItem = new InventoryItem
                {
                    ItemId = item.Id,
                    InventoryId = Inventory.Id,
                    AvailableQuantity = 0,
                    GovernorateId = Inventory.GovernorateId
                };
                await _repositoryWrapper.InventoryItem.Add(inventoryItem);
            }
        }
        
     
        return (result, null);
    }

    public async Task<(ItemDto? item, string? error)> GetById(Guid userId, Guid id, string language)
    {
        var item = await _repositoryWrapper.Item.Get(x => x.Id == id);
        if (item == null)
            return (null,
                ErrorResponseException.GenerateLocalizedResponse("Item not found", "لم يتم العثور على العنصر",
                    language));
        var date = DateTime.Now;
        var sale = await _repositoryWrapper.Sale.Get(s =>
            s.ItemId == item.Id  && date <= s.EndDate);
        if (sale != null && sale.SalePrice!=item.Price)
        {
            item.SalePercintage = ((item.Price.GetValueOrDefault() - sale.SalePrice) / item.Price.GetValueOrDefault()) * 100;
            item.SalePrice = sale.SalePrice;
            
            item.SaleStartDate = sale.StartDate;
            item.SaleEndDate = sale.EndDate;
        }
        else
        {
            item.SalePrice = null;
            item.SalePercintage = null;
            item.SaleStartDate = null;
            item.SaleEndDate = null;
        }

        var itemDto = _mapper.Map<ItemDto>(item);
        if (itemDto.SalePrice != null)
        {
            if(sale.StartDate>date)
                itemDto.SalePeriod = SalePeriod.Upcoming;
            else itemDto.SalePeriod = SalePeriod.Current;
          
        }
        else
            itemDto.SalePeriod = SalePeriod.None;
        
        var wishlistedItem =
            await _repositoryWrapper.Liked.Get(l => l.UserId == userId && l.ItemsIds.Contains(itemDto.Id));
        if (userId == null) itemDto.IsWishlist = null;
        else itemDto.IsWishlist = wishlistedItem != null;
        var reviews = await _repositoryWrapper.Review.GetAll(r => r.ItemId == itemDto.Id);
        if (reviews.data != null && reviews.data.Count > 0)
        {
            itemDto.AvgRating = (float)reviews.data.Average(r => r.Rating);
        }
        else
        {
            itemDto.AvgRating = 0;
        }

        itemDto.ReviewsCount = reviews.data.Count;
        itemDto.Name = ErrorResponseException.GenerateLocalizedResponse(item.Name, item.ArName, language);
        itemDto.MainDetails =
            ErrorResponseException.GenerateLocalizedResponse(item.MainDetails, item.ArMainDetails, language);
        itemDto.Description =
            ErrorResponseException.GenerateLocalizedResponse(item.Description, item.ArDescription, language);
        var category = await _repositoryWrapper.Category.Get(c => c.Id == item.CategoryId);
        if(category!=null)
        itemDto.CategoryName =
            ErrorResponseException.GenerateLocalizedResponse(category.Name, category.ArName, language);
      /*  var inventory = await _repositoryWrapper.Inventory.Get(i => i.Id == item.InventoryId);
        itemDto.InventoryName =
            ErrorResponseException.GenerateLocalizedResponse(inventory.Name, inventory.ArName, language);
        var governorate = await _repositoryWrapper.Governorate.Get(g => g.Id == inventory.GovernorateId);
        itemDto.GovernorateName =
            ErrorResponseException.GenerateLocalizedResponse(governorate.Name, governorate.ArName, language);*/
        itemDto.IsAddedToCart =
            await _repositoryWrapper.Cart.Get(c =>
                c.UserId == userId && c.ItemOrders.Any(i => i.ItemId == itemDto.Id)) != null;
        if (itemDto.IsAddedToCart == true)
        {
            var cart = await _repositoryWrapper.Cart.Get(c => c.UserId == userId);

            var itemOrder = await _repositoryWrapper.ItemOrder.Get(i => i.CartId == cart.Id && i.ItemId == itemDto.Id);
            itemDto.QuantityAddedToCart = itemOrder.Quantity;
        }


        return (itemDto, null);

    }
     public async Task<(List<ItemDto> items, int? totalCount, string? error)> GetAll(Guid userId, ItemFilter filter,
        string language)
    {
        //filter.Name = filter.Name?.ToLower();

        //var x = _repositoryWrapper.Item.Query();
        //x = x.Where(e =>
        //    (filter.ItemTypeId == null || e.ItemTypeId == filter.ItemTypeId) &&
        //    (filter.TradeMarkId == null || e.TradeMarkId == filter.TradeMarkId) &&
        //    (filter.SubCategoryId == null || e.CategoryId == filter.SubCategoryId)  &&

        //    (filter.IsActive == null || e.IsActive == filter.IsActive) &&


        //    (filter.PriceMin == null || e.Price >= filter.PriceMin) &&
        //    (filter.PriceMax == null || e.Price <= filter.PriceMax) &&

        //    (filter.QuantityMin == null || e.Quantity >= filter.QuantityMin) &&
        //    (filter.QuantityMax == null || e.Quantity <= filter.QuantityMax)
        //    );
        //var s = await _repositoryWrapper.Item.ExecuteQuery<ItemDto>(x, filter.PageNumber, filter.PageSize);
        var user = await _repositoryWrapper.User.Get(i => i.Id == userId);
        if(user!=null)
            if (user.InventoryId != null) filter.InventoryId = user.InventoryId;
        filter.Name = filter.Name?.ToLower();

        var queryTmp = _repositoryWrapper.Item.Query()
            .Select(e => new
            {
                Item = e,
                AvgRating = e.Reviews
                    .Where(r => r.ItemId == e.Id)
                    .Select(r => (float?)r.Rating)
                    .Average() ?? 0f,
                InventoryQuantity = _repositoryWrapper.InventoryItem.Query()
                    .Where(i => i.ItemId == e.Id && i.InventoryId == filter.InventoryId)
                    .Select(i => (int?)i.AvailableQuantity)
                    .FirstOrDefault(),
                Sale = _repositoryWrapper.Sale.Query()
                    .Where(s => s.ItemId == e.Id && s.StartDate <= DateTime.Now && s.EndDate >= DateTime.Now)
                    .Select(s => s)
                    .FirstOrDefault(),
                ReviewsCount = _repositoryWrapper.Review.Query()
                    .Count(r => r.ItemId == e.Id)
            });

        queryTmp = queryTmp.Where(e =>
          
            (filter.CategoryId == null || e.Item.CategoryId == filter.CategoryId) &&
            (filter.CategoryIds == null || filter.CategoryIds.Contains((Guid)e.Item.CategoryId)) &&
            (string.IsNullOrEmpty(filter.Name) || (e.Item.Name.ToLower().Contains(filter.Name) ||
                e.Item.ArName.ToLower().Contains(filter.Name)
                || e.Item.ItemTags.Any(t =>
                    t.Tag.Name.ToLower().Contains(filter.Name)) ||
                e.Item.RefNumber.ToLower().Contains(filter.Name))) &&

            (filter.IsActive == null || e.Item.IsActive == filter.IsActive) &&

            (filter.AvgRating == null || e.AvgRating >= filter.AvgRating) &&

            (filter.StartPrice == null || e.Item.Price >= filter.StartPrice) &&
            (filter.EndPrice == null || e.Item.Price <= filter.EndPrice ||e.Sale.SalePrice<=filter.EndPrice) &&

            (filter.Quantity == null || e.Item.AvailableQuantity >= filter.Quantity) 
            
        );

        

        if (filter.IsSale != null)
        {
            if (filter.IsSale == true)
            {
                queryTmp = queryTmp.Where(e => e.Sale != null && e.Sale.SalePrice != null);
            }
            else
            {
                queryTmp = queryTmp.Where(e => e.Sale == null || e.Sale.SalePrice == null);
            }
        }

        if (filter.GetMostSold != true)
            queryTmp = queryTmp.OrderByDescending(e => e.Item.CreationDate);
         else
            queryTmp = queryTmp.OrderByDescending(e => e.Item.TimesSold);

        var (itemsDtos, totalCount) = await _repositoryWrapper.Item.ExecuteQuery<ItemDto>(
            queryTmp.Select(e => e.Item),
            filter.PageNumber, filter.PageSize);
        
        foreach (var itemDto in itemsDtos)
        {
            itemDto.AvgRating = await _repositoryWrapper.Item.AvgRating(itemDto.Id);
            itemDto.IsWishlist = await _repositoryWrapper.Liked.Get(l => l.UserId == userId && l.ItemsIds.Contains(itemDto.Id)) != null;
            itemDto.ReviewsCount = await _repositoryWrapper.Item.ReviewsCount(itemDto.Id);
            
            
            var originalItem = await _repositoryWrapper.Item.Get(x => x.Id == itemDto.Id);
            var category = await _repositoryWrapper.Category.Get(c => c.Id == originalItem.CategoryId);

            if (category != null)
                itemDto.CategoryName = ErrorResponseException.GenerateLocalizedResponse(category.Name, category.ArName, language);

            itemDto.Name = ErrorResponseException.GenerateLocalizedResponse(originalItem.Name, originalItem.ArName, language);
            itemDto.MainDetails = ErrorResponseException.GenerateLocalizedResponse(originalItem.MainDetails, originalItem.ArMainDetails, language);
            itemDto.Description =ErrorResponseException.GenerateLocalizedResponse(originalItem.Description, originalItem.ArDescription, language);
            if(filter.InventoryId!=null){
            var InventoryItem = await _repositoryWrapper.InventoryItem.Get(i => i.ItemId == itemDto.Id && i.InventoryId == filter.InventoryId);
            if (InventoryItem != null)
            {
                itemDto.AvailableQuantity = InventoryItem.AvailableQuantity;
                itemDto.ReservedQuantity = InventoryItem.ReservedQuantity;
                itemDto.TotalQuantity = itemDto.AvailableQuantity + itemDto.ReservedQuantity;
            }
            else itemDto.AvailableQuantity = 0;
            
            }

            if (userId != null)
            {
                var cart = await _repositoryWrapper.Cart.Get(c => c.UserId == userId);
                if (cart != null)
                {
                    var itemOrder = await _repositoryWrapper.ItemOrder.Get(i => i.CartId == cart.Id && i.ItemId == itemDto.Id);
                    if (itemOrder != null)
                    {
                        itemDto.QuantityAddedToCart = itemOrder.Quantity;
                        itemDto.IsAddedToCart = true;
                    }
                }
            } 
            
            var date=DateTime.Now;
            var sale = await _repositoryWrapper.Sale.Get(s =>
                s.ItemId == itemDto.Id &&  date <= s.EndDate);
            
            if (sale != null && sale.SalePrice!=itemDto.Price)
            { 
                itemDto.SalePercintage = itemDto.Price != 0 ? (itemDto.Price - sale.SalePrice) / itemDto.Price * 100 : 0;
                itemDto.SalePrice = sale.SalePrice;
               
                itemDto.SaleStartDate = sale.StartDate;
                itemDto.SaleEndDate = sale.EndDate;

            }
            else
            {   
                itemDto.SalePrice = null;
                itemDto.SalePercintage = null;
                itemDto.SaleStartDate = null;
                itemDto.SaleEndDate = null;
            }
            if (itemDto.SalePrice != null)
            {
                if(sale.StartDate>date)
                    itemDto.SalePeriod = SalePeriod.Upcoming;
                else itemDto.SalePeriod = SalePeriod.Current;
          
            }
            else
                itemDto.SalePeriod = SalePeriod.None;
        }
        return (itemsDtos, totalCount, null);

    }

    // public async Task<(List<ItemDto> items, int? totalCount, string? error)> GetAll2(Guid userId, ItemFilter filter,
    //     string language)
    // {
    //     
    //         var user = await _repositoryWrapper.User.Get(i => i.Id == userId);
    //         if(user!=null)
    //         if (user.InventoryId != null) filter.InventoryId = user.InventoryId;
    //     
    //
    //
    // filter.Name = filter.Name?.ToLower();
    //     var (item, totalCount) = await _repositoryWrapper.Item.GetAll<ItemDto>(
    //         x => (string.IsNullOrEmpty(filter.Name) || (x.Name.ToLower().Contains(filter.Name) ||
    //                                                     x.ArName.ToLower().Contains(filter.Name)
    //                                                     || x.ItemTags.Any(t =>
    //                                                         t.Tag.Name.ToLower().Contains(filter.Name)) ||
    //                                                     x.RefNumber.ToLower().Contains(filter.Name))) &&
    //              (filter.IsActive == null || x.IsActive == filter.IsActive) &&
    //
    //              (filter.CategoryId == null || x.CategoryId == filter.CategoryId) &&
    //              (filter.CategoryIds == null || filter.CategoryIds.Contains((Guid)x.CategoryId)) &&
    //              (filter.Quantity == null || x.Quantity >= filter.Quantity));
    //     if(filter.GetMostSold==true)
    //         item=item.Take(20).OrderByDescending(i=>i.TimesSold).ToList();
    //         
    //             
    //
    //     var result = new List<ItemDto>();
    //     foreach (var itemDto in item)
    //     {
    //         var tempPrice = itemDto.Price;
    //         var reviews = await _repositoryWrapper.Review.GetAll(r => r.ItemId == itemDto.Id);
    //         if (reviews.data != null && reviews.data.Count > 0)
    //         {
    //             itemDto.AvgRating = (float)reviews.data.Average(r => r.Rating);
    //         }
    //         else
    //         {
    //             itemDto.AvgRating = 0;
    //         }
    //
    //         if (itemDto.AvgRating < filter.AvgRating)
    //         {
    //             continue;
    //         }
    //
    //         var date = DateTime.Now;
    //         var sale = await _repositoryWrapper.Sale.Get(s =>
    //             s.ItemId == itemDto.Id && date >= s.StartDate && date <= s.EndDate);
    //         if (sale != null && sale.SalePrice!=itemDto.Price)
    //         { 
    //             itemDto.SalePercintage = itemDto.Price != 0 ? (itemDto.Price - sale.SalePrice) / itemDto.Price * 100 : 0;
    //             itemDto.SalePrice = sale.SalePrice;
    //             tempPrice = sale.SalePrice;
    //            
    //             itemDto.SaleStartDate = sale.StartDate;
    //             itemDto.SaleEndDate = sale.EndDate;
    //             itemDto.IsSale = true;
    //
    //         }
    //         else
    //         {   
    //             itemDto.SalePrice = null;
    //             itemDto.SalePercintage = null;
    //             itemDto.SaleStartDate = null;
    //             itemDto.SaleEndDate = null;
    //             itemDto.IsSale = false;
    //         }
    //
    //         if (filter.IsSale == true && itemDto.SalePrice == null)
    //         {
    //             continue;
    //
    //         }
    //
    //         if (filter.EndPrice != null && (tempPrice > filter.EndPrice || tempPrice < filter.StartPrice))
    //         {
    //             continue;
    //         }
    //         if(filter.InventoryId!=null){
    //             var inventoryItem = await _repositoryWrapper.InventoryItem.Get(i => i.ItemId == itemDto.Id && i.InventoryId == filter.InventoryId);
    //             if (inventoryItem == null)
    //             {
    //                 continue;
    //             }
    //             itemDto.Quantity = inventoryItem.Quantity;
    //         }
    //
    //         var wishlistedItem =
    //             await _repositoryWrapper.Liked.Get(l => l.UserId == userId && l.ItemsIds.Contains(itemDto.Id));
    //         if (userId == null) itemDto.IsWishlist = null;
    //         else itemDto.IsWishlist = wishlistedItem != null;
    //
    //         itemDto.ReviewsCount = reviews.data.Count;
    //         var originalItem = await _repositoryWrapper.Item.Get(x => x.Id == itemDto.Id);
    //         var category = await _repositoryWrapper.Category.Get(c => c.Id == originalItem.CategoryId);
    //         if(category!=null)
    //         itemDto.CategoryName =
    //             ErrorResponseException.GenerateLocalizedResponse(category.Name, category.ArName, language);
    //         /*var inventory = await _repositoryWrapper.Inventory.Get(i => i.Id == originalItem.InventoryId);
    //         itemDto.InventoryName =
    //             ErrorResponseException.GenerateLocalizedResponse(inventory.Name, inventory.ArName, language);
    //         var governorate = await _repositoryWrapper.Governorate.Get(g => g.Id == inventory.GovernorateId);
    //         itemDto.GovernorateName =
    //             ErrorResponseException.GenerateLocalizedResponse(governorate.Name, governorate.ArName, language);*/
    //         itemDto.Name =
    //             ErrorResponseException.GenerateLocalizedResponse(originalItem.Name, originalItem.ArName, language);
    //         itemDto.MainDetails =
    //             ErrorResponseException.GenerateLocalizedResponse(originalItem.MainDetails, originalItem.ArMainDetails,
    //                 language);
    //         itemDto.Description =
    //             ErrorResponseException.GenerateLocalizedResponse(originalItem.Description, originalItem.ArDescription,
    //                 language);
    //         itemDto.IsAddedToCart =
    //             await _repositoryWrapper.Cart.Get(c =>
    //                 c.UserId == userId && c.ItemOrders.Any(i => i.ItemId == itemDto.Id)) != null;
    //         if (itemDto.IsAddedToCart == true)
    //         {
    //             var cart = await _repositoryWrapper.Cart.Get(c => c.UserId == userId);
    //
    //             var itemOrder =
    //                 await _repositoryWrapper.ItemOrder.Get(i => i.CartId == cart.Id && i.ItemId == itemDto.Id);
    //             itemDto.QuantityAddedToCart = itemOrder.Quantity;
    //         }
    //
    //         result.Add(itemDto);
    //
    //
    //     }
    //
    //     var query = result.AsQueryable();
    //     var (data, totalcount) = _repositoryWrapper.Item.ExecuteItemDtoQuery(query, filter.PageNumber, filter.PageSize);
    //     return (data, totalcount, null);
    //
    // }

    public async Task<(ItemDto? item, string? error)> Update(Guid id, ItemUpdate itemUpdate, string language)
    {
        var item = await _repositoryWrapper.Item.Get(x => x.Id == id);
        if (item == null)
            return (null,
                ErrorResponseException.GenerateLocalizedResponse("Item not found", "لم يتم العثور على العنصر",
                    language));
        _mapper.Map(itemUpdate, item);

        if (itemUpdate.CategoryId != null)
        {
            var category = await _repositoryWrapper.Category.Get(c => c.Id == itemUpdate.CategoryId);
            if (category == null)
                return (null,
                    ErrorResponseException.GenerateLocalizedResponse("Category not found", "لم يتم العثور على الفئة",
                        language));

            item.Category = category;

        }

        var result = await _repositoryWrapper.Item.Update(item);
        if (result == null)
            return (null,
                error: ErrorResponseException.GenerateLocalizedResponse("Error in updating item", "خطأ في تحديث العنصر",
                    language));
        if (itemUpdate.IsActive != null)
        {
            if (itemUpdate.IsActive == false)
            {

                var packages = await _repositoryWrapper.Package.GetAll(p => p.Items.Any(i => i.Id == item.Id),
                    p => p.Include(x => x.Items));
                    
                if (packages.data != null)
                {
                    foreach (var package in packages.data)
                    {
                        package.Items.Remove(item);
                        if(package.InActiveItems==null) package.InActiveItems = new List<Guid>();
                        package.InActiveItems.Add(item.Id);
                        package.LatestBundlePrice = package.Price;
                        if(package.Price-item.Price>0)
                        package.Price -= item.Price;
                        await _repositoryWrapper.Package.Update(package);
                    }
                }
            }
            else
            {
                var packages = await _repositoryWrapper.Package.GetAll(p => p.InActiveItems.Any(i => i == item.Id),
                    p => 
                        p.Include(x => x.Items)
                            );
                if (packages.data != null)
                {
                    foreach (var package in packages.data)
                    {
                        package.Items.Add(item);
                        if (package.InActiveItems == null) package.InActiveItems = new List<Guid>();
                        package.InActiveItems.Remove(item.Id);
                        if (package.Price != package.LatestBundlePrice)
                        {
                                package.Price += item.Price;
                           
                        }
                        await _repositoryWrapper.Package.Update(package);
                    }
                }
            }
        
        }

        return (_mapper.Map<ItemDto>(result), null);

        }
    

   public async Task<(Item? item, string? error)> Delete(Guid id, string language)
    {
        var item = await _repositoryWrapper.Item.Get(x => x.Id == id);
        if (item == null)
            return (null,
                ErrorResponseException.GenerateLocalizedResponse("Item not found", "لم يتم العثور على العنصر",
                    language));
        var result = await _repositoryWrapper.Item.SoftDelete(id);
        if (result == null)
            return (null,
                ErrorResponseException.GenerateLocalizedResponse("Error in deleting item", "خطأ في حذف العنصر",
                    language));
        var InvetoryItems = await _repositoryWrapper.InventoryItem.GetAll(i => i.ItemId == id);
        if (InvetoryItems.data != null)
        {
            foreach (var inventoryItem in InvetoryItems.data)
            {
                await _repositoryWrapper.InventoryItem.SoftDelete(inventoryItem.Id);  
            }
        }
        return (result, null);
    }

    public async Task<(Wishlist? wishlist, string? error)> AddOrRemoveItemToWishlist(Guid itemId, Guid userId,
        string language)
    {
        var item = await _repositoryWrapper.Item.GetById(itemId);
        if (item == null)
        {
            return (null,
                ErrorResponseException.GenerateLocalizedResponse("Item not found", "لم يتم العثور على العنصر",
                    language));
        }

        var wishlist = await _repositoryWrapper.Wishlist.Get(w => w.UserId == userId);
        if (wishlist == null)
        {
            wishlist = new Wishlist
            {
                UserId = userId,
            };
            await _repositoryWrapper.Wishlist.Add(wishlist);
        }

        if (wishlist.ItemsIds.Contains(itemId))
        {
            wishlist.ItemsIds.Remove(itemId);
        }
        else
        {
            wishlist.ItemsIds.Add(itemId);
        }

        await _repositoryWrapper.Wishlist.Update(wishlist);
        return (wishlist, null);

    }

    public async Task<(ICollection<ItemDto>? items, int? count, string? error)> GetMyWishlist(Guid userId,
        string language)
    {
        var wishlist = await _repositoryWrapper.Wishlist.Get(w => w.UserId == userId);
        if (wishlist == null)
        {
            return (null, 0,
                ErrorResponseException.GenerateLocalizedResponse("Wishlist is empty", "القائمة المفضلة فارغة",
                    language));
        }

        var items = new List<ItemDto>();
        foreach (var itemId in wishlist.ItemsIds)
        {
            var item = await _repositoryWrapper.Item.GetById(itemId);
            var itemDto = _mapper.Map<ItemDto>(item);
            items.Add(itemDto);
        }

        var count = items.Count;

        return (items, count, null);

    }

    public async Task<(Liked? liked, string? error)> AddOrRemoveItemToLiked(Guid itemId, Guid userId, string language)
    {
        var item = await _repositoryWrapper.Item.GetById(itemId);
        var package = await _repositoryWrapper.Package.GetById(itemId);
        if (item == null && package == null)
        {
            return (null,
                ErrorResponseException.GenerateLocalizedResponse("Item not found", "لم يتم العثور على العنصر",
                    language));
        }
        if(item!=null){
            var liked = await _repositoryWrapper.Liked.Get(l => l.UserId == userId);
            if (liked == null)
            {
                liked = new Liked
                {
                    UserId = userId,
                };
                await _repositoryWrapper.Liked.Add(liked);
            }

            if (liked.ItemsIds.Contains(itemId))
            {
                liked.ItemsIds.Remove(itemId);
            }
            else
            {
                liked.ItemsIds.Add(itemId);
            }

            await _repositoryWrapper.Liked.Update(liked);
            return (liked, null);
        }
        else{
            var liked = await _repositoryWrapper.Liked.Get(l => l.UserId == userId);
            if (liked == null)
            {
                liked = new Liked
                {
                    UserId = userId,
                };
                await _repositoryWrapper.Liked.Add(liked);
            }

            if (liked.PackagesIds.Contains(itemId))
            {
                liked.PackagesIds.Remove(itemId);
            }
            else
            {
                liked.PackagesIds.Add(itemId);
            }

            await _repositoryWrapper.Liked.Update(liked);
            return (liked, null);
        }
        
    }

    public async Task<(LikedDto likedDto, string? error)> GetMyLikedItems(Guid userId,
        string language)
    {
        var liked = await _repositoryWrapper.Liked.Get(l => l.UserId == userId);
        if (liked == null)
        {
            return (null,
                ErrorResponseException.GenerateLocalizedResponse("Liked list is empty", "قائمة الإعجاب فارغة",
                    language));
        }

        var items = new List<ItemDto>();
        foreach (var itemId in liked.ItemsIds)
        {
            var item = await _repositoryWrapper.Item.GetById(itemId);
            if(item==null|| item.IsActive==false) continue;
            
            var itemDto = _mapper.Map<ItemDto>(item);
            itemDto.IsWishlist = true;
            var date = DateTime.Now;
            var sale = await _repositoryWrapper.Sale.Get(s =>
                s.ItemId == item.Id  && date <= s.EndDate);
            if (sale != null)
            {
                itemDto.SalePrice = sale.SalePrice;
                itemDto.SalePercintage = sale.SalePercintage;
                itemDto.SaleStartDate = sale.StartDate;
                itemDto.SaleEndDate = sale.EndDate;
         
            }
            else
            {
                itemDto.SalePrice = null;
                itemDto.SalePercintage = null;
                itemDto.SaleStartDate = null;
                itemDto.SaleEndDate = null;
            }
            if (itemDto.SalePrice != null)
            {
                if(sale.StartDate>date)
                    itemDto.SalePeriod = SalePeriod.Upcoming;
                else itemDto.SalePeriod = SalePeriod.Current;
          
            }
            else
                itemDto.SalePeriod = SalePeriod.None;
            itemDto.Name = ErrorResponseException.GenerateLocalizedResponse(item.Name, item.ArName, language);
            itemDto.MainDetails =
                ErrorResponseException.GenerateLocalizedResponse(item.MainDetails, item.ArMainDetails, language);
            itemDto.Description =ErrorResponseException.GenerateLocalizedResponse(item.Description, item.ArDescription, language);
            
            items.Add(itemDto);
        }
        var packages = new List<PackageDto>();
        foreach (var packageId in liked.PackagesIds)
        {   var now = DateTime.Now;
            var package = await _repositoryWrapper.Package.Get(p=>p.Id==packageId&&p.IsActive
                &&p.StartDate<now &&p.EndDate>now, p=>p.Include(x=>x.Items));
            if(package==null) continue;
            var packageDto = _mapper.Map<PackageDto>(package);
            packageDto.IsWishlist = true;
            packageDto.IsAddedToCart =
                await _repositoryWrapper.Cart.Get(c =>
                    c.UserId == userId && c.ItemOrders.Any(i => i.PackageId == packageDto.Id)) != null;
            packageDto.Name = ErrorResponseException.GenerateLocalizedResponse(package.Name, package.ArName, language);
            packageDto.Description = ErrorResponseException.GenerateLocalizedResponse(package.Description, package.ArDescription, language);
            if (packageDto.IsAddedToCart == true)
            {
                var cart = await _repositoryWrapper.Cart.Get(c => c.UserId == userId);

                var itemOrder = await _repositoryWrapper.ItemOrder.Get(i => i.CartId == cart.Id && i.PackageId == packageDto.Id);
                packageDto.QuantityAddedToCart = itemOrder.Quantity;
            }
            packages.Add(packageDto);
        }
        var count = items.Count+packages.Count;
        var resault = new LikedDto
        {
            items = items,
            packages = packages,
            Count = count
        };

        return (resault, null);
    }

    public async Task<(Sale? sale, string? error)> AddSaleToItem(Guid itemId, double salePrice, DateTime startDate,
        DateTime endDate, string language)
    {
        var item = await _repositoryWrapper.Item.GetById(itemId);  
        if (item == null)
        {
            return (null,
                ErrorResponseException.GenerateLocalizedResponse("Item not found", "لم يتم العثور على العنصر",
                    language));
        }

        var saleExist = await _repositoryWrapper.Sale.Get(s => s.ItemId == itemId &&
                                                               ((s.StartDate <= startDate && s.EndDate >= startDate) ||
                                                                (s.StartDate <= endDate && s.EndDate >= endDate) ||
                                                                (s.StartDate >= startDate && s.EndDate <= endDate)));
        if (saleExist != null)
        {
            return (null,
                ErrorResponseException.GenerateLocalizedResponse("Item already has a sale scheduled during this period",
                    "العنصر لديه تخفيض مجدول خلال هذه الفترة", language));
        }


        var sale = new Sale
        {
            ItemId = itemId,
            SalePrice = salePrice,
            StartDate = startDate,
            EndDate = endDate,
            SalePercintage = (item.Price.GetValueOrDefault() - salePrice) / item.Price.GetValueOrDefault() * 100,
        };

        await _repositoryWrapper.Sale.Add(sale);
        return (sale, null);
    }

    public async Task<(Sale? sale, string? error)> EndSale(Guid itemid, string language)
    {
        var item = await _repositoryWrapper.Item.GetById(itemid);
        if (item == null)
        {
            return (null,
                ErrorResponseException.GenerateLocalizedResponse("Item not found", "لم يتم العثور على العنصر",
                    language));
        }

        var date = DateTime.Now;
        var sale = await _repositoryWrapper.Sale.Get(s =>
            s.ItemId == item.Id);
        if (sale == null)
        {
            return (null,
                ErrorResponseException.GenerateLocalizedResponse("Sale doesn't exist",
                    "لم يتم العثور على التخفيض ", language));
        }
        

        item.SaleId = null;
        item.SalePrice = null;
        item.SaleStartDate = null;
        item.SaleEndDate = null;
        item.SalePercintage = null;
        await _repositoryWrapper.Item.Update(item);
        if(sale.StartDate>date)
        {
            await _repositoryWrapper.Sale.SoftDelete(sale.Id);
            return (sale, null);
        }
        sale.EndDate = DateTime.Now;
        await _repositoryWrapper.Sale.Update(sale);
        return (sale, null);
    }

    public async Task<(Sale? sale, string? error)> DeleteScheduledSale(Guid saleId, string language)
    {
        var sale = await _repositoryWrapper.Sale.Get(s => s.Id == saleId);
        if (sale == null)
        {
            return (null,
                ErrorResponseException.GenerateLocalizedResponse("Sale not found", "لم يتم العثور على التخفيض",
                    language));
        }

        var date = DateTime.Now;
        if (sale.EndDate < date)
        {
            return (null,
                ErrorResponseException.GenerateLocalizedResponse("Sale already ended", "انتهى التخفيض بالفعل",
                    language));
        }

        if (sale.StartDate < date)
        {
            return (null,
                ErrorResponseException.GenerateLocalizedResponse("Sale already started", "بدأ التخفيض بالفعل",
                    language));
        }

        var item = await _repositoryWrapper.Item.GetById(sale.ItemId.GetValueOrDefault());
        if (item == null)
        {
            return (null,
                ErrorResponseException.GenerateLocalizedResponse("Item not found", "لم يتم العثور على العنصر",
                    language));
        }

        item.SaleId = null;
        item.SalePrice = null;
        item.SaleStartDate = null;
        item.SaleEndDate = null;
        item.SalePercintage = null;
        await _repositoryWrapper.Item.Update(item);
        var result = await _repositoryWrapper.Sale.SoftDelete(saleId);
        if (result == null)
        {
            return (null,
                ErrorResponseException.GenerateLocalizedResponse("Error in deleting sale", "خطأ في حذف التخفيض",
                    language));
        }

        return (result, null);
    }




    public async Task<(List<ItemDto> items, string? error)> GetAllSoldItems(OrderStatisticsFilter filter,
        string language)
    {
        var orderItems = await _repositoryWrapper.OrderItem.GetAll();
        if (orderItems.data == null || orderItems.data.Count == 0)
        {
            return (null,
                ErrorResponseException.GenerateLocalizedResponse("No sold items found", "لم يتم العثور على عناصر مباعة",
                    language));
        }

        var soldItems = new List<ItemDto>();
        foreach (var orderItem in orderItems.data)
        {
            var item = await _repositoryWrapper.Item.Get(i=>i.Id==orderItem.ItemId);
            if (item != null &&
               // (filter.InventoryId == null || item.InventoryId == filter.InventoryId) &&
                (filter.CategoryId == null || item.CategoryId == filter.CategoryId))
            {
                var itemDto = _mapper.Map<ItemDto>(item);
                soldItems.Add(itemDto);
            }
        }


        return (soldItems, null);
    }

    public async Task<(PriceRangeDto priceRangeDto, string? error)> GetPriceRange(string language)
    {

        var items = _context.Items.Where(i => i.IsActive == true && !i.Deleted);
        var lowestPrice = items.Min(i => i.Price);
        var highestPrice = items.Max(i => i.Price);
        var now=DateTime.Now;
        var lowestSalePrice = items.Where(i => i.SalePrice != null && i.SaleStartDate<=now && i.SaleEndDate>=now).Min(i => i.SalePrice);
        
        if (lowestSalePrice < lowestPrice)
            lowestPrice = lowestSalePrice;     
        var pricerangedto = new PriceRangeDto
        {
            LowestPrice = lowestPrice,
            HighestPrice = highestPrice
        };

        return (pricerangedto, null);
    }

    public async Task<(List<ItemDto> items, int? totalCount, string? error)> ItemsYouMayLike(BaseFilter filter, Guid? ItemId,Guid? userId,string language)
    {
        int NumofItems = 4;
        var allItems =
            await _repositoryWrapper.Item.GetAllQueryable(i => i.IsActive == true && i.Id != ItemId && !i.Deleted);
        var suggestedItems = new List<Item>();
        if (ItemId == null && userId == null)
        {
            suggestedItems = await allItems.Take(4).ToListAsync();
        }
        else
        {
            var currentItem = await _repositoryWrapper.Item.Get(i => i.Id == ItemId);
            Category? currentCategory = null;
            if (currentItem != null)
            {
                 currentCategory = await _repositoryWrapper.Category.Get(c => c.Id == currentItem.CategoryId);
            }

            var categoriesOfInterest = new List<Category>();

            if (userId != null)
            {
                var lastOrder = await _repositoryWrapper.Order.GetLastOrder((Guid)userId);
                
                if (lastOrder != null && lastOrder.OrderItem != null && lastOrder.OrderItem.Count > 0)
                {
                    var orderItemIds = lastOrder.OrderItem.Where(i=>i.ItemId!=null).Select(i => i.ItemId).ToList();
                    var itemsInLastOrder =
                        await _repositoryWrapper.Item.GetAll(i => orderItemIds.Contains(i.Id));
                    foreach (var item in itemsInLastOrder.data)
                    {
                        var category = await _repositoryWrapper.Category.Get(c => c.Id == item.CategoryId);
                        if (category != null && !categoriesOfInterest.Contains(category))
                            categoriesOfInterest.Add(category);
                    }
                }


                var userCart =
                    await _repositoryWrapper.Cart.Get(c => c.UserId == userId, c => c.Include(x => x.ItemOrders));
             
                if (userCart != null && userCart.ItemOrders != null && userCart.ItemOrders.Count > 0)
                {
                    var itemIds=userCart.ItemOrders.Where(i=>i.ItemId!=null).Select(i => i.ItemId).ToList();
                    var itemsInCart =
                        await _repositoryWrapper.Item.GetAll(i =>itemIds.Contains(i.Id));
                    foreach (var item in itemsInCart.data)
                    {
                        var category = await _repositoryWrapper.Category.Get(c => c.Id == item.CategoryId);
                        if (category != null&& !categoriesOfInterest.Contains(category))
                            categoriesOfInterest.Add(category);
                    }
                }
            }

            if(currentCategory!=null)
            {
                suggestedItems = await allItems.Where(i => i.CategoryId == currentCategory.Id && i.Id != ItemId).Take(NumofItems/2).ToListAsync();
                NumofItems -= suggestedItems.Count;
            }
            if (categoriesOfInterest.Count > 0)
            {
               var  categoryIds = categoriesOfInterest.Select(c => c.Id).ToList();
                
                var itemsOfInterest = await allItems.Where(i => categoryIds.Contains(i.Id) && i.Id != ItemId).OrderBy(_ => Guid.NewGuid())
                    .Take(NumofItems).ToListAsync();
                suggestedItems.AddRange(itemsOfInterest);
            }
            else
            {
                var randomItems = await allItems.OrderBy(_ => Guid.NewGuid()).Take(NumofItems).ToListAsync();
                suggestedItems.AddRange(randomItems);
            }
            suggestedItems = suggestedItems
                .GroupBy(item => item.Id)
                .Select(group => group.First())
                .ToList();
            
            
        }
        if(suggestedItems.Count<4)
        {
            var randomItems = await allItems.Where(i=>!suggestedItems.Select(s=>s.Id).Contains(i.Id)).OrderBy(_ => Guid.NewGuid()).Take(4-suggestedItems.Count).ToListAsync();
            suggestedItems.AddRange(randomItems);
        }
        var itemDtos = _mapper.Map<List<ItemDto>>(suggestedItems);
        foreach (var itemDto in itemDtos)
        {
            var date = DateTime.Now;
            var sale = await _repositoryWrapper.Sale.Get(s =>
                s.ItemId == itemDto.Id  && date <= s.EndDate);
            if (sale != null)
            {
                itemDto.SalePrice = sale.SalePrice;
                itemDto.SalePercintage = sale.SalePercintage;
                itemDto.SaleStartDate = sale.StartDate;
                itemDto.SaleEndDate = sale.EndDate;
             
            }
            else
            {
                itemDto.SalePrice = null;
                itemDto.SalePercintage = null;
                itemDto.SaleStartDate = null;
                itemDto.SaleEndDate = null;
            }
            if (itemDto.SalePrice != null)
            {
                if(sale.StartDate>date)
                    itemDto.SalePeriod = SalePeriod.Upcoming;
                else itemDto.SalePeriod = SalePeriod.Current;
          
            }
            else
                itemDto.SalePeriod = SalePeriod.None;

            var Item = await _repositoryWrapper.Item.Get(i => i.Id == itemDto.Id);
            itemDto.Name = ErrorResponseException.GenerateLocalizedResponse(Item.Name, Item.ArName, language);
            itemDto.MainDetails =
                ErrorResponseException.GenerateLocalizedResponse(Item.MainDetails, Item.ArMainDetails, language);
            itemDto.Description =
                ErrorResponseException.GenerateLocalizedResponse(Item.Description, Item.ArDescription, language);
            var category = await _repositoryWrapper.Category.Get(c => c.Id == Item.CategoryId);
            if(category!=null)
            itemDto.CategoryName =
                ErrorResponseException.GenerateLocalizedResponse(category.Name, category.ArName, language);
           /* var inventory = await _repositoryWrapper.Inventory.Get(i => i.Id == itemDto.InventoryId);
            itemDto.InventoryName =
                ErrorResponseException.GenerateLocalizedResponse(inventory.Name, inventory.ArName, language);
            var governorate = await _repositoryWrapper.Governorate.Get(g => g.Id == inventory.GovernorateId);
            itemDto.GovernorateName =
                ErrorResponseException.GenerateLocalizedResponse(governorate.Name, governorate.ArName, language)*/
        }
         return (itemDtos,itemDtos.Count,null);
    }

    private string GenerateRefNumber(string categoryName)
    {
        
        var lastRef = _context.RefNumbers.FirstOrDefault();
        if (lastRef == null)
        {
            lastRef=new SequentialNumbers();
            _context.RefNumbers.Add(lastRef);
        }
       lastRef.LastRefNumber++;
        _context.SaveChanges();
        return "#"+categoryName.Substring(0, 3).ToUpper() + lastRef.LastRefNumber.ToString();
        
    }
}
