
using Microsoft.EntityFrameworkCore;
using Deli.DATA;
using Deli.DATA.DTOs.User;
using Deli.Entities;
using Deli.Helpers;
using Deli.Interface;

using Deli.Repository;
using Deli.Respository;
using Deli.Services;
using Jahiz.Services;

namespace Deli.Extensions;

public static class ApplicationServicesExtension
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services, IConfiguration config)
    {
        
        services.AddControllers()
            .AddNewtonsoftJson(options =>
            {
                options.SerializerSettings.ReferenceLoopHandling = Newtonsoft.Json.ReferenceLoopHandling.Ignore;
            });
        services.AddScoped<ICouponServices, CouponServices>();
        services.AddAutoMapper(typeof(UserMappingProfile).Assembly);
        services.AddScoped<ITokenService, TokenService>();
        services.AddScoped<IRepositoryWrapper, RepositoryWrapper>();
        services.AddScoped<IUserService, UserService>();
        // here to add
services.AddScoped<IShareHolderServices, ShareHolderServices>();
services.AddScoped<ITransactionServices, TransactionServices>();
services.AddScoped<IWalletServices, WalletServices>();
services.AddScoped<IVehiclesService, VehiclesService>();
services.AddScoped<ICashierCustomerServices, CashierCustomerServices>();
services.AddScoped<IContactUsServices,ContactUsServices>();
services.AddScoped<ITestmonialsServices, TestmonialsServices>();
services.AddScoped<IPartnersServices, PartnersServices>();
services.AddScoped<IStateServices, StateServices>();
services.AddScoped<IDeliveryGuyServices, DeliveryGuyServices>();
services.AddScoped<ITransferServices, TransferServices>();
services.AddScoped<IInventoryItemServices, InventoryItemServices>();
services.AddScoped<IExcelServices, ExcelServices>();
        services.AddScoped<PermissionSeeder>();
        services.AddScoped<RoleSeeder>();
        services.AddScoped<AuthorizeActionFilter>();
services.AddScoped<IRoleService, RoleService>();
services.AddScoped<IItemTagServices, ItemTagServices>();
services.AddScoped<ITagServices, TagServices>();
services.AddScoped<IPackageServices, PackageServices>();
services.AddScoped<IItemOrderServices, ItemOrderServices>();
services.AddScoped<ICartService,CartService>();
        services.Configure<FacebookAuthSettings>(config.GetSection("FacebookAuthSettings"));
    
        services.AddScoped<IAboutUsServices, AboutUsServiceses>();
services.AddScoped<IReviewServices, ReviewServices>();
services.AddScoped<IFinancialReportService, FinancialReportService>();
services.AddScoped<IHomepageServices, HomePageServices>();
services.AddScoped<EmailService>();

services.AddScoped<IFeedBackServices, FeedBackServices>();
services.AddScoped<INewsServices, NewsServices>();
services.AddScoped<IAppSettingsServices, AppSettingsServices>();
services.AddScoped<IOrderItemServices, OrderItemServices>();
services.AddScoped<INotificationServices, NotificationServices>();
services.AddScoped<IOrderServices, OrderServices>();
services.AddScoped<IAddressServices, AddressServices>();
services.AddScoped<ICategoryServices, CategoryServices>();
services.AddScoped<IItemServices, ItemServices>();
services.AddScoped<IInventoryServices, InventoryServices>();
services.AddScoped<ModelValidation>();
services.AddScoped<IGovernorateServices, GovernorateServices>();
services.AddScoped<AppsettingsSeeder>();
services.AddScoped<GoogleTokenInfo>();
 services.AddScoped<GovernorateSeeder>();
 services.AddScoped<RefNumberSeeder>();

        services.AddScoped<IMessageServices, MessageServices>();
        services.AddScoped<IFileService, FileService>();
            services.AddSingleton<UsersHub>();
        services.AddHttpClient();
        var serviceProvider = services.BuildServiceProvider();



        // var permissionSeeder = serviceProvider.GetService<PermissionSeeder>();
        // permissionSeeder.SeedPermissions();
        //
        // var roles = serviceProvider.GetService<RoleSeeder>();
        // roles.AddRole();
        //
        // var appsettingsSeeder = serviceProvider.GetService<AppsettingsSeeder>();
        // appsettingsSeeder.SeedAppsettings();
        //  var govermantSeeder = serviceProvider.GetService<GovernorateSeeder>();
        //  govermantSeeder.SeedGovernorates();


        return services;
    }
}
// ttt
