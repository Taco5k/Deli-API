using AutoMapper;
using Deli.DATA.DTOs;
using Deli.DATA.DTOs.cart;
using Deli.DATA.DTOs.Cart;
using Deli.DATA.DTOs.CashierOrderLog;
using Deli.DATA.DTOs.Item;
using Deli.DATA.DTOs.roles;
using Deli.DATA.DTOs.User;
using Deli.Entities;
using OneSignalApi.Model;
using Notification = Deli.Entities.Notification;


namespace Deli.Helpers;

public class UserMappingProfile : Profile
{
    public UserMappingProfile()

    {
        var baseUrl = "http://db.example.internal:3387/";
            //"http://db.example.internal:3387/";

            
        CreateMap<UserDto, AppUser>();
        CreateMap<UpdateUserForm, AppUser>().ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null));
        CreateMap<AppUser, UserDto>()
            .ForMember(r => r.Role, src => src.MapFrom(src => src.Role.Name))
            .ForMember(dest => dest.Image,
                opt => opt.MapFrom(src => src.Image != null ? Utils.Util.Url + src.Image : null));
        CreateMap<RegisterForm, App>()
            .ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null));

      
        CreateMap<AppUser, AppUser>();


        // here to add
CreateMap<Questions, QuestionsDto>();
CreateMap<QuestionsForm,Questions>();
CreateMap<QuestionsUpdate,Questions>().ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null));
CreateMap<Testmonials, TestmonialsDto>();
CreateMap<TestmonialsForm,Testmonials>();
CreateMap<TestmonialsUpdate,Testmonials>().ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null));
CreateMap<Partners, PartnersDto>();
CreateMap<PartnersForm,Partners>();
CreateMap<PartnersUpdate,Partners>().ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null));
CreateMap<Statistics, StatisticssDto>();
CreateMap<StatisticsForm,Statistics>();
CreateMap<StatisticsUpdate,Statistics>().ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null));
CreateMap<State, StateDto>();
CreateMap<StateForm,State>();
CreateMap<StateUpdate,State>().ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null));
CreateMap<DeliveryGuy, DeliveryGuyDto>();
CreateMap<DeliveryGuyForm,DeliveryGuy>();
CreateMap<DeliveryGuyUpdate,DeliveryGuy>().ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null));
         CreateMap<ItemTransfer, OrderItemForm>();
        CreateMap<OrderItemForm, ItemTransfer>();
        CreateMap<ItemTransfer, OrderItemTransferDto>();
CreateMap<Transfer, TransferDto>();
CreateMap<TransferForm,Transfer>();
CreateMap<TransferAcceptForm,Transfer>().ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null));
CreateMap<InventoryItem, InventoryItemDto>();
CreateMap<InventoryItemForm,InventoryItem>();
CreateMap<InventoryItemUpdate,InventoryItem>().ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null));
        CreateMap<Coupon, CouponDto>().ForMember(dest=>dest.IsActive,
                opt=>opt.MapFrom((src=>src.ExpiryDate>DateTime.Now && src.UsageLimit>src.UsageCount&&src.IsActive)))
            .ForMember(dest=>dest.UsageCount,
                opt=>opt.MapFrom(src=>src.UsedCoupons.Count))
            .ForMember(dest=>dest.UsersWhoUsedtheCoupon,
                opt=>opt.MapFrom(src=>src.UsedCoupons.Select(usedCoupon=>usedCoupon.UserId).ToList()));
        CreateMap<CouponForm,Coupon>();
        CreateMap<CouponUpdate,Coupon>().ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null));
CreateMap<Permission, PermissionDto>();
CreateMap<RolePermission, RolePermissionDto>();
CreateMap<RolePermissionForm,RolePermission>();
CreateMap<RolePermissionUpdate,RolePermission>().ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null));
CreateMap<Role, RoleDto>();
CreateMap<RoleForm,Role>();
CreateMap<ItemTag, ItemTagDto>();
CreateMap<ItemTagForm,ItemTag>();
CreateMap<ItemTagUpdate,ItemTag>().ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null));
CreateMap<Tag, TagDto>();
CreateMap<TagForm,Tag>();
CreateMap<TagUpdate,Tag>().ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null));
CreateMap<Package, PackageDto>()
    .ForMember(dest => dest.IsActive, opt => opt.MapFrom(src =>
        src.IsActive &&
        DateTime.Now >= src.StartDate &&
        DateTime.Now <= src.EndDate &&
        !(src.Items.Any(item => item.Quantity < 1))
            ? true
            : false
    ))
    .ForMember(dest => dest.Price,
        opt => opt.MapFrom(src => src.Price))
    .ForMember(dest => dest.Image, opt => opt.MapFrom(src => Utils.Util.Url + src.Image))
    //.ForMember(dest => dest.DiscountPercentage,
      //  opt => opt.MapFrom(src => src.Items.Any() ? ((src.Items.Sum(item => item.Price) - src.Price) / src.Items.Sum(item => item.Price)) * 100 : 0))
    .ForMember(dest => dest.Image, opt => opt.MapFrom(src => Utils.Util.Url + src.Image))
    .ForMember(dest=>dest.EnName,
        opt=>opt.MapFrom(src=>src.Name))
    .ForMember(dest=>dest.EnDescription,
        opt=>opt.MapFrom(src=>src.Description))
    .ForMember(dest=>dest.ArName,
        opt=>opt.MapFrom(src=>src.ArName))
    .ForMember(dest=>dest.ArDescription,
        opt=>opt.MapFrom(src=>src.ArDescription));



CreateMap<PackageForm,Package>();
CreateMap<PackageUpdate,Package>().ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null));
        CreateMap<ItemOrder, ItemOrderDto>()
            .ForMember(dest => dest.ItemId, opt => opt.MapFrom(src => src.ItemId))
            .ForMember(dest => dest.Quantity, opt => opt.MapFrom(src => src.Quantity))
            .ForMember(dest => dest.Item, opt => opt.MapFrom(src => src.Item));
        CreateMap<ItemOrder, CartOrderDto>()
            .ForMember(dest => dest.Name, opt => opt.MapFrom(src =>src.IsPackage==true?src.Package.Name:src.Item.Name))
            .ForMember(dest => dest.OriginalPrice, opt => opt.MapFrom(src => src.IsPackage==true?(double)src.Package.Price:src.Item.Price))
            .ForMember(dest => dest.Price, opt => opt.MapFrom(src => src.IsPackage==true?(double)src.Package.Price:src.Item.Price))
            .ForMember(dest => dest.Quantity, opt => opt.MapFrom(src => src.Quantity))
            .ForMember(dest => dest.ItemId, opt => opt.MapFrom(src =>src.IsPackage==true?src.PackageId:src.ItemId))
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
            .ForMember(dest => dest.Image, opt => opt.MapFrom(src =>baseUrl+(src.IsPackage==true?src.Package.Image:src.Item.MainImage)));;
        CreateMap<ItemOrderForm,ItemOrder>();
CreateMap<ItemOrderUpdate,ItemOrder>().ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null));
CreateMap<Cart, CartDto>()
    .ForMember(dest => dest.CartOrderDto, opt => opt.MapFrom(src => src.ItemOrders))
    .ForMember(dest => dest.TotalPrice, opt => opt.MapFrom(src => src.TotalPrice))
    .ForMember(dest => dest.UserId, opt => opt.MapFrom(src => src.UserId))
    .ForMember(dest => dest.User, opt => opt.MapFrom(src => src.User));
CreateMap<CartDto, Cart>();
CreateMap<CartForm,Cart>();
CreateMap<CartUpdate,Cart>().ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null));
CreateMap<NewsSubscribedUser, NewsSubscribedUserDto>();
CreateMap<NewsSubscribedUserForm,NewsSubscribedUser>();
CreateMap<NewsSubscribedUserUpdate,NewsSubscribedUser>().ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null));
CreateMap<WhoAreWe, WhoAreWeDto>().ForMember(dest => dest.Image1,
        opt => opt.MapFrom(src => Utils.Util.Url + src.Image1))
    .ForMember(dest => dest.Image2
        , opt => opt.MapFrom(src => Utils.Util.Url + src.Image2))
    .ForMember(dest => dest.Image3
        , opt => opt.MapFrom(src => Utils.Util.Url + src.Image3));
    
CreateMap<WhoAreWeForm,WhoAreWe>();
CreateMap<WhoAreWeUpdate,WhoAreWe>().ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null));
CreateMap<DiscoverDeli, DiscoverDeliDto>().ForMember(dest=>dest.Image,
    opt=>opt.MapFrom(src=>Utils.Util.Url+src.Image));
CreateMap<DiscoverDeliForm,DiscoverDeli>();
CreateMap<DiscoverDeliUpdate,DiscoverDeli>().ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null));
CreateMap<QualityTools, QualityToolsDto>().ForMember(dest=>dest.Image,
    opt=>opt.MapFrom(src=>Utils.Util.Url+src.Image));
CreateMap<QualityToolsForm,QualityTools>();
CreateMap<QualityToolsUpdate,QualityTools>().ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null));
CreateMap<MileStone, MileStoneDto>().ForMember(dest=>dest.Image,
    opt=>opt.MapFrom(src=>Utils.Util.Url+src.Image));
CreateMap<MileStoneForm,MileStone>();
CreateMap<MileStoneUpdate,MileStone>().ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null));
CreateMap<OurMission, OurMissionDto>().ForMember(dest=>dest.Image,
    opt=>opt.MapFrom(src=>Utils.Util.Url+src.Image));
CreateMap<OurMissionForm,OurMission>();
CreateMap<OurMissionUpdate,OurMission>().ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null));
CreateMap<DeliDifference, DeliDifferenceDto>().ForMember(dest=>dest.Image,
    opt=>opt.MapFrom(src=>Utils.Util.Url+src.Image));
CreateMap<DeliDifferenceForm,DeliDifference>();
CreateMap<DeliDifferenceUpdate,DeliDifference>().ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null));
CreateMap<Review, ReviewDto>().ForMember(dest=>dest.UserImage,
    opt=>opt.MapFrom(src=>src.User.Image!=null? Utils.Util.Url+src.User.Image:null))
    .ForMember(dest=>dest.UserName,
        opt=>opt.MapFrom(src=>src.User.FullName));
CreateMap<ReviewForm,Review>();
CreateMap<ReviewUpdate,Review>().ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null));
CreateMap<Sale, SaleDto>();
CreateMap<SaleForm,Sale>();
CreateMap<SaleUpdate,Sale>().ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null));
CreateMap<Liked, LikedDto>();
CreateMap<LikedForm,Liked>();
CreateMap<LikedUpdate,Liked>().ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null));
CreateMap<Wishlist, WishlistDto>();
CreateMap<WishlistForm,Wishlist>();
CreateMap<WishlistUpdate,Wishlist>().ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null));
CreateMap<FeedBack, FeedBackDto>();
CreateMap<FeedBackForm,FeedBack>();
CreateMap<FeedBackUpdate,FeedBack>().ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null));
CreateMap<News, NewsDto>().ForMember(dest=>dest.Image,
    opt=>opt.MapFrom(src=>Utils.Util.Url+src.Image))
    .ForMember(dest=>dest.EnTitle,
        opt=>opt.MapFrom(src=>src.Title))
    .ForMember(dest=>dest.EnDescription,
        opt=>opt.MapFrom(src=>src.Description))
            .ForMember(dest=>dest.ArTitle,
                opt=>opt.MapFrom(src=>src.ArTitle))
            .ForMember(dest=>dest.ArDescription,
        opt=>opt.MapFrom(src=>src.ArDescription));
        
CreateMap<NewsForm,News>();
CreateMap<NewsUpdate,News>().ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null));
CreateMap<Appsettings, AppsettingsDto>();
CreateMap<AppsettingsForm,Appsettings>();
CreateMap<AppsettingsUpdate,Appsettings>().ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null));
        
CreateMap<Notification, NotificationDto>();
CreateMap<NotificationForm,Notification>();
CreateMap<NotificationUpdate,Notification>().ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null));
CreateMap<Order, OrderDto>()
    .ForMember(dest => dest.OrderItemDto, opt => opt.MapFrom(src => src.OrderItem))
    .ForMember(dest => dest.ClientName, opt => opt.MapFrom(src => src.User.FullName))
    .ForMember(dest => dest.ClientEmail, opt => opt.MapFrom(src => src.User.Email))
    .ForMember(dest => dest.orderstatus, opt => opt.MapFrom(src => src.OrderStatus.ToString()))
    .ForMember(dest => dest.User, opt => opt.MapFrom(src => src.User))
    .ForMember(dest => dest.GovernorateId,
        opt => opt.MapFrom(src => src.Address.GovernorateId))
    .ForMember(dest => dest.CashierTotalPaidPrice,
        opt => opt.MapFrom(src =>src.CashierOrderLogs!=null? src.CashierOrderLogs.Sum(log => log.PaidPrice):0));
CreateMap<CashierOrderLog, CashierOrderLogDto>();
CreateMap<CashierOrderFormDto, Order>();
CreateMap<OrderForm, Order>()
    .ForMember(e => e.OrderStatus, opt => opt.MapFrom(src => OrderStatus.Pending));
CreateMap<OrderUpdate,Order>().ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null));
CreateMap<OrderItem, OrderItemDto>()
    .ForMember(dest=>dest.Id,opt=>opt.MapFrom(src=>src.Id))
    .ForMember(dest=>dest.ItemId,
        opt=>opt.MapFrom(src=>src.IsPackage==true?src.PackageId:src.ItemId))
    .ForMember(dest=>dest.Name,opt=>opt.MapFrom(src=>src.IsPackage==true?src.Package.Name:src.Item.Name))
    .ForMember(dest=>dest.ItemPrice,
        opt=>opt.MapFrom(src=>src.IsPackage==true?src.Package.Price:src.Item.Price))
    .ForMember(dist => dist.Image,
        opt => opt.MapFrom(src => baseUrl + (src.IsPackage==true?src.Package.Image:src.Item.MainImage)));
    
    //
CreateMap<OrderItemForm,OrderItem>();
CreateMap<OrderItemUpdate,OrderItem>().ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null));

CreateMap<Address, AddressDto>();
CreateMap<AddressForm,Address>();
CreateMap<AddressUpdate,Address>().ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null));
CreateMap<Category, CategoryDto>().ForMember(dest=>dest.Image,
    opt=>opt.MapFrom(src=>Utils.Util.Url+src.Image))
    .ForMember(dest=>dest.NumOfItems,
        opt=>opt.MapFrom(src=>src.Items!=null?
            src.Items.Where(i=>i.Deleted==false).Count():0))
    .ForMember(dest=>dest.EnName,
        opt=>opt.MapFrom(src=>src.Name))
    .ForMember(dest=>dest.ArName,
        opt=>opt.MapFrom(src=>src.ArName))
.ForMember(dest=>dest.EnDescription,
    opt=>opt.MapFrom(src=>src.Description))
    .ForMember(dest=>dest.ArDescription,
        opt=>opt.MapFrom(src=>src.ArDescription));
    
    
        

    
CreateMap<CategoryForm,Category>();
CreateMap<CategoryUpdate,Category>().ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null));
CreateMap<Item, ItemDto>()
    .ForMember(dest => dest.MainImage, opt => opt.MapFrom(src => Utils.Util.Url + src.MainImage))
    .ForMember(dist => dist.imaages,
        opt => opt.MapFrom(src =>
            src.imaages == null ? new string[0] : ImageListConfig(src.imaages.ToList()).ToArray()))
    //.ForMember(dist => dist.InventoryName, opt => opt.MapFrom(src => src.Inventory!.Name))
    .ForMember(dist => dist.Tags, opt => opt.MapFrom(src => src.ItemTags.Select(tag => tag.Tag.Name).ToList()))
    .ForMember(dest=>dest.EnName,
        opt=>opt.MapFrom(src=>src.Name))
    .ForMember(dest=>dest.EnMainDetails,
        opt=>opt.MapFrom(src=>src.MainDetails))
    .ForMember(dest=>dest.EnDescription,
        opt=>opt.MapFrom(src=>src.Description))
    .ForMember(dest=>dest.ArName,
        opt=>opt.MapFrom(src=>src.ArName))
    .ForMember(dest=>dest.ArMainDetails,
        opt=>opt.MapFrom(src=>src.ArMainDetails))
    .ForMember(dest=>dest.ArDescription,
        opt=>opt.MapFrom(src=>src.ArDescription));

   // .ForMember(dist => dist.GovernorateName, opt => opt.MapFrom(src => src.Inventory!.Governorate!.Name))
   // .ForMember(dest => dest.Quantity,
    //    opt => opt.MapFrom(src => src.InventoryItems.Where(i=>i.Deleted==false).Sum(item => item.Quantity)));
    
    
CreateMap<ItemForm,Item>();
CreateMap<ItemUpdate,Item>().ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null));
CreateMap<Inventory, InventoryDto>().ForMember(dest => dest.GovernorateName,
    opt => opt.MapFrom(src => src.Governorate.Name))
    .ForMember(dest => dest.EnName,
        opt => opt.MapFrom(src => src.Name))
    .ForMember(dest => dest.ArName,
        opt=>opt.MapFrom(src=>src.ArName));
    
CreateMap<InventoryForm,Inventory>();
CreateMap<InventoryUpdate,Inventory>().ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null));
CreateMap<Governorate, GovernorateDto>()
    .ForMember(dest => dest.EnName,
        opt => opt.MapFrom(src => src.Name))
    .ForMember(dest => dest.ArName,
        opt=>opt.MapFrom(src=>src.ArName));

CreateMap<GovernorateForm, Governorate>();
  
CreateMap<GovernorateUpdate,Governorate>().ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null));
CreateMap<Message, MessageDto>();
CreateMap<MessageForm,Message>();
CreateMap<MessageUpdate,Message>().ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null));
    }
    public static List<string> ImageListConfig(List<string>? images)
    {
        if (images == null)
        {
            return new List<string>();
        }

        return images.Select(image => Utils.Util.Url + image).ToList();
    }
}
