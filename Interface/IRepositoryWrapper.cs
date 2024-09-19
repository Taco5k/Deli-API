namespace Deli.Interface;

public interface IRepositoryWrapper
{
    IUserRepository User { get; }

    // here to add
IShareHolderRepository ShareHolder{get;}
ITransactionRepository Transaction{get;}
IWalletRepository Wallet{get;}
IEmailRepository Email{get;}
IDeliveryOrderRepository DeliveryOrder{get;}
IVehicleRepository Vehicle{get;}
ICashierCustomerRepository CashierCustomer{get;}
IQuestionsRepository Questions{get;}
ITestmonialsRepository Testmonials{get;}
IPartnersRepository Partners{get;}
IStatisticsRepository Statistics{get;}
IStateRepository State{get;}
IDeliveryGuyRepository DeliveryGuy{get;}
ITransferRepository Transfer{get;}
IInventoryItemRepository InventoryItem{get;}
    IUsedCouponRepository UsedCoupon{get;} 
    ICouponRepository Coupon{get;}
IPermissionRepository Permission{get;}
IRolePermissionRepository RolePermission{get;}
IRoleRepository Role{get;}
IItemTagRepository ItemTag{get;}
ITagRepository Tag{get;}
IPackageRepository Package{get;}
IItemOrderRepository ItemOrder{get;}
ICartRepository Cart{get;}
INewsSubscribedUserRepository NewsSubscribedUser{get;}
IWhoAreWeRepository WhoAreWe{get;}
IDiscoverDeliRepository DiscoverDeli{get;}
IQualityToolsRepository QualityTools{get;}
IMileStoneRepository MileStone{get;}
IOurMissionRepository OurMission{get;}
IDeliDifferenceRepository DeliDifference{get;}
IReviewRepository Review{get;}
ISaleRepository Sale{get;}
ILikedRepository Liked{get;}
IWishlistRepository Wishlist{get;}
IFeedBackRepository FeedBack{get;}

INewsRepository News{get;}
IAppsettingsRepository Appsettings{get;}
IOrderItemRepository OrderItem{get;}
INotificationRepository Notification{get;}
IOrderRepository Order{get;}
IAddressRepository Address{get;}
ICategoryRepository Category{get;}
IItemRepository Item{get;}
IInventoryRepository Inventory{get;}
IGovernorateRepository Governorate{get;}
IMessageRepository Message{get;}

}
