using Microsoft.EntityFrameworkCore;
using Deli.Entities;

namespace Deli.DATA;

public class DataContext : DbContext
{
    public DataContext(DbContextOptions options) : base(options)
    {
    }


    public DbSet<AppUser> Users { get; set; }
    


    // here to add
public DbSet<ShareHolder> ShareHolders { get; set; }
public DbSet<Transaction> Transactions { get; set; }
public DbSet<Wallet> Wallets { get; set; }
public DbSet<Email> Emails { get; set; }
public DbSet<DeliveryOrder> DeliveryOrders { get; set; }
public DbSet<Vehicle> Vehicles { get; set; }
public DbSet<CashierCustomer> CashierCustomers { get; set; }
public DbSet<Questions> Questionss { get; set; }
public DbSet<Testmonials> Testmonialss { get; set; }
public DbSet<Partners> Partnerss { get; set; }
public DbSet<Statistics> Statisticss { get; set; }
public DbSet<State> States { get; set; }
public DbSet<DeliveryGuy> DeliveryGuys { get; set; }
public DbSet<Transfer> Transfers { get; set; }
    public DbSet<InventoryItem> InventoryItems { get; set; }
    public DbSet<UsedCoupon> UsedCoupons { get; set; }
    public DbSet<Coupon> Coupons { get; set; }
    public DbSet<Permission> Permissions { get; set; }
   
    public DbSet<Role> Roles { get; set; }
    public DbSet<RolePermission> RolePermissions { get; set; }
    public DbSet<SequentialNumbers> RefNumbers { get; set; }
    public DbSet<ItemTag> ItemTags { get; set; }
    public DbSet<Tag> Tags { get; set; }
    public DbSet<Package> Packages { get; set; }
    public DbSet<ItemOrder> ItemOrders { get; set; }
    public DbSet<Cart> Carts { get; set; }
    public DbSet<NewsSubscribedUser> NewsSubscribedUsers { get; set; }
    public DbSet<DiscoverDeli> DiscoverDelis { get; set; }
    public DbSet<WhoAreWe> WhoAreWes { get; set; }
    public DbSet<QualityTools> QualityToolss { get; set; }
    public DbSet<MileStone> MileStones { get; set; }
    public DbSet<OurMission> OurMissions { get; set; }
    public DbSet<DeliDifference> DeliDifferences { get; set; }
    public DbSet<Review> Reviews { get; set; }
    public DbSet<Sale> Sales { get; set; }
    public DbSet<Liked> Likeds { get; set; }
    public DbSet<Wishlist> Wishlists { get; set; }
    public DbSet<FeedBack> FeedBacks { get; set; }
    public DbSet<News> Newss { get; set; }
    public DbSet<Appsettings> Appsettingss { get; set; }
    public DbSet<OrderItem> OrderItems { get; set; }
    public DbSet<Order> Orders { get; set; }
    public DbSet<Address> Addresss { get; set; }
    public DbSet<Category> Categorys { get; set; }
    public DbSet<Item> Items { get; set; }
    public DbSet<Inventory> Inventorys { get; set; }
    public DbSet<Governorate> Governorates { get; set; }
    public DbSet<Message> Messages { get; set; }
    public DbSet<Notification> Notifications { get; set; }
    public DbSet<CashierOrderLog> CashierOrderLogs { get; set; }


    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<RolePermission>().HasKey(rp => new { rp.RoleId, rp.PermissionId });
        modelBuilder.Entity<Transfer>().OwnsMany(t => t.ItemOrders);
        modelBuilder.Entity<AppUser>()
            .HasOne(u => u.Vehicle)
            .WithOne(v => v.User)
            .HasForeignKey<Vehicle>(v => v.UserId);
        modelBuilder.Entity<DeliveryGuy>()
            .HasOne(d => d.Vehicle)
            .WithOne(v => v.DeliveryGuy)
            .HasForeignKey<Vehicle>(v => v.DeliveryGuyId); // Assuming Vehicle has a DeliveryGuyId foreign key property
        modelBuilder.Entity<WalletOwner>()
            .HasDiscriminator<string>("WalletOwnerType")
            .HasValue<AppUser>("AppUser");
        modelBuilder.Entity<WalletOwner>()
            .HasOne(wo => wo.Wallet)
            .WithOne(w => w.WalletOwner)
            .HasForeignKey<Wallet>(w => w.WalletOwnerId); // Assuming Wallet has a WalletOwnerId foreign key property

        // new DbInitializer(modelBuilder).Seed();
    }
   
    public virtual async Task<int> SaveChangesAsync(Guid? userId = null)
    {
        // await OnBeforeSaveChanges(userId);
        var result = await base.SaveChangesAsync();
        return result;
    }
}



public class DbContextOptions<T>
{
}
