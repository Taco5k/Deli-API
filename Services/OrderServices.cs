using AutoMapper;
using AutoMapper.QueryableExtensions;
using Deli.DATA;
using Deli.DATA.DTOs;
using Deli.DATA.DTOs.Cart;
using Deli.DATA.DTOs.CashierOrderLog;
using Deli.DATA.DTOs.Item;
using Deli.Entities;
using Deli.Helpers;
using Deli.Helpers.OneSignal;
using Deli.Interface;
using Microsoft.EntityFrameworkCore;
using Tweetinvi.Core.Models.Properties;

namespace Deli.Services;


public interface IOrderServices
{
    Task<(OrderDto? order, string? error)> Create(OrderForm form, string language);
    
    Task<(List<OrderDto> orders, int? totalCount, string? error)> GetAll(OrderFilter filter,Guid userId, string language);
    
    Task<(OrderDto order, string? error)> GetById(Guid id, string language);

    Task<(CheckCouponDto checkCouponDto, string? error)> CheckCouponBeforeOrder(string couponCode, Guid userId,
        string language);
    
    Task<(DeliveryPriceDto deliveryPrice, string? error)> CalculateDeliveryPrice(Guid userId,Guid? AddressId,string language,Guid? governorateId);
   // Task<(Order? order, string? error)> Update(Guid id , OrderUpdate orderUpdate, string language);
    Task<(string? done, string? error)> Approve(Guid id, Guid userId, string language,Guid? DeliveryId);
    Task<(string? done, string? error)> Delivered(Guid id, Guid userId, string language);
    Task<(string? done, string? error)> PickedUp(Guid id, Guid userId, string language);
    Task<(string? done, string? error)> Delivering(Guid id, Guid userId, string language);
    Task<(string? done, string? error)>  Cancel(Guid id, Guid userId, string language);
    Task<(string? done, string? error)> Reject(Guid id, Guid userId, string language);
    Task<(string? done, string? error)> Rating(Guid id, Guid userId, RatingOrderForm ratingOrderForm, string language);
    

    Task<(OrderDto? order, string? error)> Delete(Guid id, string language);
    Task<(List<OrderDto>order ,int? totalCount, string? error)> GetMyOrders(MyOrderFilter filter,Guid userId, string language);
    Task<OrderStatisticsDto> GetOrderStatistics(OrderStatisticsFilter filter, string language);
    Task<FinancialReport> CreateFinancialReport();
    //Task<(Order? order, string? error)> CreateOrderFromCart(Guid userId, string language);

    Task<(OrderDto? order, string? error)> CreateOrderByCashier(CashierOrderFormDto form, Guid userId, string language);
    Task<(OrderDto? order, string? error)> PayCashierOrder(Guid id,decimal price, Guid userId, string language);
    Task<(List<CashierOrderLogDto>? logs, string? error)> GetCashierOrderLog(Guid id, string language);
    Task<bool> CheckForChangeOrderStatusPermission(Guid userId, OrderStatus orderStatus);
}

public class OrderServices : IOrderServices
{
    private readonly IMapper _mapper;
    private readonly IRepositoryWrapper _repositoryWrapper;
    private readonly DataContext _context;
    private readonly ICartService _cartService;
    private readonly EmailService _emailService;

    public OrderServices(
        IMapper mapper,
        IRepositoryWrapper repositoryWrapper,
        DataContext context,
        ICartService cartService,
        EmailService emailService
    )
    {
        _mapper = mapper;
        _repositoryWrapper = repositoryWrapper;
        _context = context;
        _cartService = cartService;
        _emailService = emailService;
    }

    public async Task<(DeliveryPriceDto deliveryPrice, string? error)> CalculateDeliveryPrice(Guid userId,Guid? AddressId,string language,Guid? GovernorateId)
    {
        var address = await _repositoryWrapper.Address.Get(x => x.Id == AddressId);
        if (address == null &&GovernorateId==null)
            return (null,
                ErrorResponseException.GenerateLocalizedResponse("Address not found", "العنوان غير موجود", language));
        if(GovernorateId==null)
        GovernorateId = address.GovernorateId;
        
        bool ShowLateWarning = false;
        var carts = await _repositoryWrapper.Cart.GetAll<CartDto>(x => x.UserId == userId);
        if (carts.data == null || !carts.data.Any())
        {
            return (null, ErrorResponseException.GenerateLocalizedResponse("Cart Not Found", "السلة غير موجودة", language));
        }

        var cart = carts.data.FirstOrDefault();

        foreach (var orderItemForm in cart.CartOrderDto)
        {
            var item = await _repositoryWrapper.Item.Get(x => x.Id == orderItemForm.ItemId);
            var package =
                await _repositoryWrapper.Package.Get(x => x.Id == orderItemForm.ItemId, i => i.Include(s => s.Items));
            if (item == null && package == null)
                return (null,
                    ErrorResponseException.GenerateLocalizedResponse("One of the Items is not found",
                        "احد المنتجات غير موجود", language));


            if (package != null)
            {
                var mappedPackage = _mapper.Map<PackageDto>(package);
                if (package.IsActive == false)
                    return (null,
                        ErrorResponseException.GenerateLocalizedResponse("Package is not active", "الحزمة غير متاحة",
                            language));
                foreach (var i in package.Items)
                {
                    if (i.AvailableQuantity < orderItemForm.Quantity)
                        return (null,
                            ErrorResponseException.GenerateLocalizedResponse(
                                $"The quantity for '{package.Name}' is not available ",
                                $"الكمية غير متوفرة ل{package.ArName}", language));
                    int? Quantity = orderItemForm.Quantity;
                    var (inventoryId, IsOuterDelivery) = await GetInventoryForItem(address.Id, i.Id, Quantity);
                    if(IsOuterDelivery)
                        ShowLateWarning = true;
                    
                   
                }
            }
            else
            {
                if (item.AvailableQuantity < orderItemForm.Quantity) 
                    return (null,
                        ErrorResponseException.GenerateLocalizedResponse(
                            $"The quantity for '{item.Name}' is not available ", $"الكمية غير متوفرة ل{item.ArName}",
                            language));
                var (inventoryId, IsOuterDelivery) = await GetInventoryForItem(address.Id, item.Id, orderItemForm.Quantity);
                if(IsOuterDelivery)
                    ShowLateWarning = true;
                
                
                
            }
        }
        var deliveryPrice = await GetDeliveryPrice(GovernorateId);
        var dto = new DeliveryPriceDto()
        {
            DeliveryPrice = deliveryPrice,
            ShowWarning = ShowLateWarning
            
        };
        return (dto, null);
        
    }


    public async Task<(OrderDto? order, string? error)> Create(OrderForm form, string language)
    {
        if(await CheckOrderLockStatus())
            return (null,
                ErrorResponseException.GenerateLocalizedResponse("Orders are temporarily locked", "الطلبات مقفلة حاليا", language));
        
        var address = await _repositoryWrapper.Address.Get(x => x.Id == form.AddressId);
        if (address == null)
            return (null,
                ErrorResponseException.GenerateLocalizedResponse("Address not found", "العنوان غير موجود", language));
        var governorateId = address.GovernorateId;
        if (!await _context.Governorates.AnyAsync(e => e.Id == governorateId && !e.Deleted))
            return (null,
                ErrorResponseException.GenerateLocalizedResponse("Gov not found", "المحافظة غير موجودة", language));
        
        var user = await _context.Users.FirstOrDefaultAsync(e => e.Id == form.UserId && !e.Deleted);
        if (user == null)
            return (null,
                ErrorResponseException.GenerateLocalizedResponse("User not found", "المستخدم غير موجودة", language));
        
        bool ShowLateWarning = false;
        
        var order = _mapper.Map<Order>(form);
        order.OrderNumber = GenerateOrderNumber();
        order.FullName = user.FullName;
        order.Email = user.Email;
        order.PhoneNumber = address.PhoneNumber;
        order.AddName = address.Name;
        order.AddId = address.Id;
        order.AddFullAddress = address.FullAddress;
        order.AddLatitude = address.Latitude;
        order.AddLongitude = address.Longitude;
        order.AddGovernorateId = address.GovernorateId;
        order.AddStateId = address.StateId;
        order.AddPhoneNumber = address.PhoneNumber;
        

        try
        {
            await _context.Orders.AddAsync(order);
        }
        catch (Exception e)
        {
            return (null,
                ErrorResponseException.GenerateLocalizedResponse("Error in Creating a Order", "خطأ في انشاء الطلب",
                    language));
        }

        decimal totalPrice = 0;
        decimal deliveryPrice = 0;

        var cart = await _context.Carts
            .Where(e => e.UserId == user.Id)
            .ProjectTo<CartDto>(_mapper.ConfigurationProvider)
            .FirstOrDefaultAsync();
        if (cart == null)
            return (null,
                ErrorResponseException.GenerateLocalizedResponse("Cart not found", "السلة غير موجودة", language));
        
        foreach (var cartOrderDto in cart.CartOrderDto)
        {
            var item = await _repositoryWrapper.Item.Get(x => x.Id == cartOrderDto.ItemId);
            var package = await _repositoryWrapper.Package.Get(x => x.Id == cartOrderDto.ItemId, i => i.Include(s => s.Items));
            if (item == null && package == null)
                return (null,
                    ErrorResponseException.GenerateLocalizedResponse("One of the Items is not found",
                        "احد المنتجات غير موجود", language));
            
            if (package != null)
            {
                var mappedPackage = _mapper.Map<PackageDto>(package);
                if (package.IsActive == false)
                    return (null,
                        ErrorResponseException.GenerateLocalizedResponse($"Package {package.Name}  is not active", $"الحزمة {package.ArName} غير متاحة",
                            language));
                foreach (var i in package.Items)
                {
                    if(i.IsActive==false) continue;
                    if (i.AvailableQuantity < cartOrderDto.Quantity)
                        return (null,
                            ErrorResponseException.GenerateLocalizedResponse(
                                $"The quantity for '{package.Name}' is not available ",
                                $"الكمية غير متوفرة ل{package.ArName}", language));
                    int? Quantity = cartOrderDto.Quantity;
                    var (inventoryId, IsOuterDelivery) = await GetInventoryForItem(address.Id, i.Id, Quantity);
                    if (inventoryId == null)
                        return (null,
                            ErrorResponseException.GenerateLocalizedResponse("Failed to Create Order",
                                "حصل خطأ في انشاء الطلب", language));
                    order.InventoryId = inventoryId;
                    
                }

               

                var orderItem = new OrderItem();
                orderItem.PackageId = package.Id;
                orderItem.Quantity = cartOrderDto.Quantity;
                orderItem.OrderId = order.Id;
                orderItem.ItemPrice = package.Price;
                orderItem.IsPackage = true;
                totalPrice += orderItem.Quantity * (decimal)(package.Price ?? 0.0);
                await _repositoryWrapper.OrderItem.Add(orderItem);
            } 
            else
            {
                if (item.IsActive == false)
                    return (null,
                        ErrorResponseException.GenerateLocalizedResponse(
                            $"The item {item.Name} is not active , please remove it from the cart ",
                            $"العنصر {item.ArName} غير متاح", language));
                if (item.AvailableQuantity < cartOrderDto.Quantity)
                    return (null,
                        ErrorResponseException.GenerateLocalizedResponse(
                            $"The quantity for '{item.Name}' is not available ", $"الكمية غير متوفرة ل{item.ArName}",
                            language));
                var (inventoryId, IsOuterDelivery) = await GetInventoryForItem(address.Id, item.Id, cartOrderDto.Quantity);
                if (inventoryId == null)
                    return (null,
                        ErrorResponseException.GenerateLocalizedResponse("Failed to Create Order",
                            "حصل خطأ في انشاء الطلب", language));
                order.InventoryId = inventoryId;
                
                var date = form.OrderDate;
                var sale = await _repositoryWrapper.Sale.Get(s =>
                    s.ItemId == item.Id && date >= s.StartDate && date <= s.EndDate);
                if (sale != null)
                {
                    item.Price = sale.SalePrice;
                }

                var orderItem = new OrderItem();
                orderItem.ItemId = item.Id;
                orderItem.Quantity = cartOrderDto.Quantity;
                orderItem.OrderId = order.Id;
                orderItem.ItemPrice = item.Price;


                totalPrice += orderItem.Quantity * (decimal)(item.Price);
                await _repositoryWrapper.OrderItem.Add(orderItem);
            }
        }
        bool IsFreeShipping = false;
        if (form.CouponCode != null)
        {
            var (discount,isPercentage,isFreeShipping, error) = await CheckCoupon(form.CouponCode, user.Id,language);
            if (error != null)
                return (null, error);
            var oldTotalPrice = totalPrice;
            if (isPercentage)
                totalPrice = ((100 - discount) / 100) * totalPrice;
            else
                totalPrice -= discount;
            order.CouponDiscount = oldTotalPrice - totalPrice;
            IsFreeShipping = isFreeShipping;
            
        }
        order.ItemTotalPrice = totalPrice;

        deliveryPrice = await GetDeliveryPrice(governorateId);
        if (IsFreeShipping)
            deliveryPrice = 0;
        
        order.DeliveryPrice = deliveryPrice;
        order.TotalPrice = totalPrice + deliveryPrice;
        var updatedOrder = await _repositoryWrapper.Order.Update(order);
        if (updatedOrder == null)
            return (null,
                ErrorResponseException.GenerateLocalizedResponse("Error in creating order", "خطأ في انشاء الطلب الطلب",
                    language));
      
        var coupon= await _repositoryWrapper.Coupon.Get(x => x.Code == form.CouponCode);
        if (coupon != null)
        {
            await _repositoryWrapper.UsedCoupon.Add(new UsedCoupon()
            {
                CouponId=coupon.Id,
                UserId=user.Id
            });
            coupon.UsageCount++;
            await _repositoryWrapper.Coupon.Update(coupon);
        }
        await _repositoryWrapper.Cart.Delete(cart.Id);
        
        await _emailService.SendEmailForCreatedOrder(user.Email, updatedOrder,order.AddFullAddress);
        var AdminsToNotify = await _repositoryWrapper.User.GetAll(u => u.InventoryId == order.InventoryId);
        string[] AdminIds = AdminsToNotify.data.Select(u => u.Id.ToString()).ToArray();
        var oneSignalNotification = new Notification
        {
            Title = "New Order",
            Description = "New Order",
            UserIds = AdminIds
        };
        OneSignal.SendNoitications(oneSignalNotification, AdminIds);
        await _repositoryWrapper.Notification.Add(oneSignalNotification);

        return (_mapper.Map<OrderDto>(updatedOrder), null);
        
    }
    public async Task<(CheckCouponDto checkCouponDto, string? error)> CheckCouponBeforeOrder(string couponCode, Guid userId, string language)
    {
        var (discount,isPercentage,isFreeShipping, error) = await CheckCoupon(couponCode, userId, language);
        if (error != null)
            return (null,error);
        var carts =await _cartService.GetMyCart(userId, language);
        if (carts.error != null)
            return (null,carts.error);
        
        var totalPrice = carts.data.TotalPrice;
        if (isPercentage)
            totalPrice = ((100 - discount) / 100) * totalPrice;
        else
            totalPrice -= discount;
        var dto = new CheckCouponDto()
          {
              Discount = discount,
              TotalPriceAfterDiscount = totalPrice,
              IsPercentage = isPercentage,
              IsFreeShipping = isFreeShipping
              
          };
        return (dto, null);
        
    }

    public async Task<(List<OrderDto> orders, int? totalCount, string? error)> GetAll(OrderFilter filter,Guid userId,
        string language)
    {   
        var user = await _repositoryWrapper.User.Get(x => x.Id == userId);
        if(user!=null && user.InventoryId!=null)
            filter.InventoryId = user.InventoryId;

        var orders = await _repositoryWrapper.Order.GetAll<OrderDto>(
            x =>
                ((filter.FullName == null || x.FullName.Contains(filter.FullName)) &&
                 (filter.PhoneNumber == null || x.PhoneNumber.Contains(filter.PhoneNumber)) &&
                 (filter.IsCashierOrderCompleted == null ||
                  x.IsCashierOrderCompleted == filter.IsCashierOrderCompleted) &&
                 (filter.InventoryId == null || x.InventoryId == filter.InventoryId) &&
                 (filter.UserId == null || x.UserId.ToString() == filter.UserId) &&
                 (filter.StartDate == null || (x.OrderDate > filter.StartDate && x.OrderDate < filter.EndDate)) &&
                 (filter.OrderStatus == null || x.OrderStatus == filter.OrderStatus) &&
                 (filter.Note == null || x.Note.Contains(filter.Note)) &&
                 (filter.OrderNumber == null || x.OrderNumber == filter.OrderNumber) &&
                 (filter.IsCashierOrder == null || x.IsCashierOrder == filter.IsCashierOrder) &&
                 (filter.AddressId == null || x.AddId == filter.AddressId) &&
                 (filter.Rating == null || x.Rating >= filter.Rating)) &&
                (filter.DeliveryId == null || x.DeliveryId == filter.DeliveryId)&&
                (filter.CashierCustomerId == null || x.CashierCustomerId == filter.CashierCustomerId)&&
            (filter.IsRequestedForTransfer == null || x.IsRequestedForTransfer == filter.IsRequestedForTransfer)&&
            (!filter.ShowPickedUpAndDeliveringOnly || (x.OrderStatus == OrderStatus.PickedUp || x.OrderStatus == OrderStatus.Delivering)),
            
            filter.PageNumber, filter.PageSize);
        foreach (var order in orders.data)
        {
            foreach (var orderitemdto in order.OrderItemDto)
            {
                var orderitem = await _repositoryWrapper.OrderItem.Get(x => x.Id == orderitemdto.Id);
                if (orderitem.IsPackage)
                {
                    var package = await _repositoryWrapper.Package.Get(x => x.Id == orderitem.PackageId);
                    if (package != null)
                        orderitemdto.Name =
                            ErrorResponseException.GenerateLocalizedResponse(package.Name, package.ArName, language);
                }
                else
                {
                    var item = await _repositoryWrapper.Item.Get(x => x.Id == orderitem.ItemId);
                    if (item != null)
                        orderitemdto.Name =
                            ErrorResponseException.GenerateLocalizedResponse(item.Name, item.ArName, language);
                }
            }
            State state = new State();
            var governorate = await _repositoryWrapper.Governorate.Get(x => x.Id == order.AddGovernorateId); ;
       
            state = await _repositoryWrapper.State.Get(x => x.Id ==order.AddStateId);



            if (governorate != null)
            {
                order.GovernorateName =
                    ErrorResponseException.GenerateLocalizedResponse(governorate.Name, governorate.ArName, language);


                order.AddGovernorateName =
                    ErrorResponseException.GenerateLocalizedResponse(governorate.Name, governorate.ArName, language);
            }

            if(state!=null && state.Name!=null)
                order.AddStateName =
                    ErrorResponseException.GenerateLocalizedResponse(state.Name, state.ArName,
                        language);
            var inventory = await _repositoryWrapper.Inventory.Get(x => x.Id == order.InventoryId);
            if (inventory != null)
                order.InventoryName = ErrorResponseException.GenerateLocalizedResponse(inventory.Name, inventory.ArName, language);
        }
        
        return (orders.data, orders.totalCount, null);
    }

    public async Task<(OrderDto? order, string? error)> GetById(Guid id, string language) //todo fix 
    {
        var order = await _repositoryWrapper.Order.Get<OrderDto>(x => x.Id == id);
        if (order == null)
            return (null,
                ErrorResponseException.GenerateLocalizedResponse("Order not found", "الطلب غير موجود", language));
      
        
            foreach (var orderitemdto in order.OrderItemDto)
            {
                var orderitem = await _repositoryWrapper.OrderItem.Get(x => x.Id == orderitemdto.Id);
                if (orderitem.IsPackage)
                {
                    var package = await _repositoryWrapper.Package.Get(x => x.Id == orderitem.PackageId);
                    orderitemdto.Name =
                        ErrorResponseException.GenerateLocalizedResponse(package.Name, package.ArName, language);
                }
                else
                {
                    var item = await _repositoryWrapper.Item.Get(x => x.Id == orderitem.ItemId);
                    orderitemdto.Name =
                        ErrorResponseException.GenerateLocalizedResponse(item.Name, item.ArName, language);
                }
            }


            var resault = order;
        State state = new State();
        var governorate = await _repositoryWrapper.Governorate.Get(x => x.Id == resault.AddGovernorateId); ;
       
            state = await _repositoryWrapper.State.Get(x => x.Id ==resault.AddStateId);
        
           

        if (governorate != null)
           resault.GovernorateName =
                ErrorResponseException.GenerateLocalizedResponse(governorate.Name, governorate.ArName, language);
        
            
            resault.AddGovernorateName =
                ErrorResponseException.GenerateLocalizedResponse(governorate.Name, governorate.ArName, language);
            
        if(state!=null && state.Name!=null)
            resault.AddStateName =
                ErrorResponseException.GenerateLocalizedResponse(state.Name, state.ArName,
                    language);
        var inventory = await _repositoryWrapper.Inventory.Get(x => x.Id == resault.InventoryId);
        if (inventory != null)
            resault.InventoryName = ErrorResponseException.GenerateLocalizedResponse(inventory.Name, inventory.ArName, language);

        return (resault, null);
    }

   

     public async Task<(string? done, string? error)> Approve(Guid id, Guid userId, string language,Guid? DeliveryId)
    {
        // Validate the order
        Dictionary<Item,int> ItemsToUpdate=new Dictionary<Item, int>();
        Dictionary<Item,int> PackageItemsToUpdate=new Dictionary<Item, int>();
        
        var order = await _repositoryWrapper.Order.Get(x => x.Id == id);

        if (order == null) return (null, "الطلب غير موجود");
        if(DeliveryId==null)
            return (null,
                ErrorResponseException.GenerateLocalizedResponse("DeliveryId is required", "يرجى تحديد مندوب التوصيل", language));
        var delivery = await _repositoryWrapper.User.Get(x => x.Id == DeliveryId);
        if (delivery == null)
            return (null,
                ErrorResponseException.GenerateLocalizedResponse("Delivery not found", "المندوب غير موجود", language));
        if (order.OrderStatus != OrderStatus.Pending)
            return (null,
                ErrorResponseException.GenerateLocalizedResponse("Order is not pending", "الطلب ليس معلق", language));
        var user = await _repositoryWrapper.User.Get(x => x.Id == userId);
        if (user == null)
            return (null,
                ErrorResponseException.GenerateLocalizedResponse("User not found", "المستخدم غير موجود", language));
        var orderUser=await _repositoryWrapper.User.Get(u=>u.Id==order.UserId);
        if (orderUser == null)
            return (null,
                ErrorResponseException.GenerateLocalizedResponse("The User Who ordered is deleted", "المستخدم الذي قام بالطلب محذوف", language));
        
        // A Super Admin manages every warehouse; other office users only approve orders from their own.
        var role = await _repositoryWrapper.Role.Get(x => x.Id == user.RoleId);
        if(role?.Name!="Super Admin" && (user.InventoryId==null ||user.InventoryId!=order.InventoryId))
            return (null,
                ErrorResponseException.GenerateLocalizedResponse("User not allowed to approve this order", "المستخدم غير مسموح له بالموافقة على هذا الطلب", language));


        
        var OrderItems = await _repositoryWrapper.OrderItem.GetAll(x => x.OrderId == id);

        foreach (var OrderItem in OrderItems.data)
        {
            // validate the package quantity
            if (OrderItem.IsPackage)
            {
                var package =
                    await _repositoryWrapper.Package.Get(x => x.Id == OrderItem.PackageId, i => i.AsNoTracking().Include(s => s.Items));
                if (package == null)
                    return (null,
                        ErrorResponseException.GenerateLocalizedResponse("One of the packages is not found",
                            "احد الحزم غير متوفر", language));
                foreach (var item in package.Items)
                {
                    var InventoryItem = await _repositoryWrapper.InventoryItem.Get(x =>
                        x.InventoryId == order.InventoryId && x.ItemId == item.Id);
                    if (InventoryItem.AvailableQuantity < OrderItem.Quantity)
                        return (null,
                            ErrorResponseException.GenerateLocalizedResponse(
                                $"The quantity for '{package.Name}' is not available ",
                                $"الكمية غير متوفرة ل{package.ArName}", language));
                    // item.AvailableQuantity -= orderCar.Quantity;
                    // item.TimesSold += orderCar.Quantity;
                    // int? Quantity = orderCar.Quantity;
                    // InventoryItem.AvailableQuantity -= Quantity;
                    // InventoryItemsToUpdate.Add(InventoryItem);
                    PackageItemsToUpdate.Add(item,OrderItem.Quantity);
                }

                
            }
            // validate the item quantity
            else
            {
                var item = await _repositoryWrapper.Item.Get(x => x.Id == OrderItem.ItemId);
                if (item == null)
                    return (null,
                        ErrorResponseException.GenerateLocalizedResponse("One of the ite ms is not found",
                            "احد العناصر غير متوفر", language));
                var InventoryItem = await _repositoryWrapper.InventoryItem.Get(x =>
                    x.InventoryId == order.InventoryId && x.ItemId == item.Id);
                if (InventoryItem==null|| InventoryItem.AvailableQuantity < OrderItem.Quantity )
                    return (null,
                        ErrorResponseException.GenerateLocalizedResponse(
                            $"The quantity for '{item.Name}' is not available ", $"الكمية غير متوفرة ل{item.ArName}",
                            language));
                ItemsToUpdate.Add(item,OrderItem.Quantity);
            }

        }
        // update the items quantity
        foreach (var (item,quantity) in ItemsToUpdate)
        {
            var InventoryItem = await _repositoryWrapper.InventoryItem.Get(x =>
                x.InventoryId == order.InventoryId && x.ItemId == item.Id);
            InventoryItem.AvailableQuantity -= quantity;
            InventoryItem.ReservedQuantity += quantity;
            await _repositoryWrapper.InventoryItem.Update(InventoryItem);
            item.AvailableQuantity -= quantity;
            item.ReservedQuantity += quantity;
            await _repositoryWrapper.Item.Update(item);
        }
        // update the package items quantity
        foreach (var (packageItem,quantity) in PackageItemsToUpdate)
        {
            var item = await _repositoryWrapper.Item.Get(x => x.Id == packageItem.Id);
            var InventoryItem = await _repositoryWrapper.InventoryItem.Get(x =>
                x.InventoryId == order.InventoryId && x.ItemId == item.Id);
            InventoryItem.AvailableQuantity -= quantity;
            InventoryItem.ReservedQuantity += quantity;
            await _repositoryWrapper.InventoryItem.Update(InventoryItem);
            item.AvailableQuantity -= quantity;
            item.ReservedQuantity += quantity;
            await _repositoryWrapper.Item.Update(item);
        }
        order.OrderStatus = OrderStatus.Accepted;
        order.DateOfAccepted = DateTime.Now;
        order.DeliveryId = DeliveryId;


        var update = await _repositoryWrapper.Order.Update(order);
        if (update == null)
            return (null,
                ErrorResponseException.GenerateLocalizedResponse("Error in updating order", "خطأ في تحديث الطلب",
                    language));

        
    
        
            var notificationForm = new Notification
            {
                Title = ErrorResponseException.GenerateLocalizedResponse("Order Accepted", "تمت الموافقة على الطلب", user.language.ToString()),
                Description = ErrorResponseException.GenerateLocalizedResponse("Order Accepted", "تمت الموافقة على الطلب", user.language.ToString()),
                UserId = order.UserId,
                NotifyFor = order.UserId.ToString(),

            };
            await _repositoryWrapper.Notification.Add(notificationForm);
            
        var oneSignalNotification = new Notification
        {
            Title = ErrorResponseException.GenerateLocalizedResponse("Order Accepted", "تمت الموافقة على الطلب", user.language.ToString()),
            Description = ErrorResponseException.GenerateLocalizedResponse("Order Accepted", "تمت الموافقة على الطلب", user.language.ToString()),
            UserId = order.UserId
        };
        OneSignal.SendNoitications(oneSignalNotification, [order.UserId.ToString()], false);
        await _repositoryWrapper.Notification.Add(oneSignalNotification);
         notificationForm = new Notification
        {
            Title = ErrorResponseException.GenerateLocalizedResponse("New Order Needs Delivery", "هناك طلب جديد يحتاج الى توصيل", "ar"),
            Description =  ErrorResponseException.GenerateLocalizedResponse("New Order Needs Delivery", "هناك طلب جديد يحتاج الى توصيل", "ar"),
            UserId = order.DeliveryId,
            NotifyFor = order.DeliveryId.ToString(),
        };
        await _repositoryWrapper.Notification.Add(notificationForm);
         oneSignalNotification = new Notification
        {
            Title =  ErrorResponseException.GenerateLocalizedResponse("New Order Needs Delivery", "هناك طلب جديد يحتاج الى توصيل", "ar"),
            Description =  ErrorResponseException.GenerateLocalizedResponse("New Order Needs Delivery", "هناك طلب جديد يحتاج الى توصيل", "ar"),
            UserId = order.DeliveryId
        };
        OneSignal.SendNoitications(oneSignalNotification, [order.DeliveryId.ToString()], false);
        await _repositoryWrapper.Notification.Add(notificationForm);

        return (
            ErrorResponseException.GenerateLocalizedResponse("The order has been accepted", "تمت الموافقة على الطلب",
                language), null);
    }
     public async Task<(string? done, string? error)> Delivered(Guid id, Guid userId, string language)
    {
        var order = await _repositoryWrapper.Order.Get(x => x.Id == id, i => i.AsNoTracking().Include(s => s.OrderItem));
        if (order == null)
            return (null,
                ErrorResponseException.GenerateLocalizedResponse("Order not found", "الطلب غير موجود", language));
        if(order.OrderStatus!=OrderStatus.Delivering)
            return (null,
                ErrorResponseException.GenerateLocalizedResponse("Order is not Delivering status", "الطلب ليس في حالة التوصيل", language));
        if(order.DeliveryId!=userId)
            return (null,
                ErrorResponseException.GenerateLocalizedResponse("You are not allowed to deliver this order", "غير مسموح لك بتوصيل هذا الطلب", language));
        order.OrderStatus = OrderStatus.Delivered;
        order.DateOfDelivered = DateTime.Now;
        var update = await _repositoryWrapper.Order.Update(order);
        var user=await _repositoryWrapper.User.Get(x => x.Id == order.UserId);
        if(user!=null)
        user.SuccessfullOrders++;
        await _repositoryWrapper.User.Update(user);
        foreach (var orderItem in order.OrderItem)
        {
            if (orderItem.IsPackage)
            {
                var package = await _repositoryWrapper.Package.Get(x => x.Id == orderItem.PackageId, i => i.AsNoTracking().Include(s => s.Items));
                foreach (var packageItem in package.Items)
                {
                    var item = await _repositoryWrapper.Item.Get(x => x.Id == packageItem.Id);
                    item.TimesSold += orderItem.Quantity;
                    await _repositoryWrapper.Item.Update(item);
                }
                package.Items = null;
                package.TimesSold += orderItem.Quantity;
                await _repositoryWrapper.Package.Update(package);
                
            }
            else
            {
                var item = await _repositoryWrapper.Item.Get(x => x.Id == orderItem.ItemId);
                item.TimesSold += orderItem.Quantity;
                await _repositoryWrapper.Item.Update(item);
            }
            
            
               
        }
       
        var notificationForm = new Notification
        {
            Title = ErrorResponseException.GenerateLocalizedResponse("Order Delivered", "تم توصيل الطلب", user.language.ToString()),
            Description = ErrorResponseException.GenerateLocalizedResponse("Order Delivered", "تم توصيل الطلب", user.language.ToString()),
            UserId = order.UserId,
            NotifyFor = order.UserId.ToString(),
        };
        await _repositoryWrapper.Notification.Add(notificationForm);
        //OneSignal.SendNoitications(notificationForm, userId.ToString());
        var oneSignalNotification = new Notification
        {
            Title = ErrorResponseException.GenerateLocalizedResponse("Order Delivered", "تم توصيل الطلب", language),
            Description = ErrorResponseException.GenerateLocalizedResponse("Order Delivered", "تم توصيل الطلب", language),
            UserId = order.UserId
        };
        OneSignal.SendNoitications(oneSignalNotification, [order.UserId.ToString()], false);

        if (update == null)
            return (null,
                ErrorResponseException.GenerateLocalizedResponse("Error in updating order", "خطأ في تحديث الطلب",
                    language));
        await _emailService.SendEmailForCompletedOrder(order.Email, order,order.AddFullAddress);
        
        //  await emailService.SendEmail(order.Email, ErrorResponseException.GenerateLocalizedResponse("Order Shipped", "تمت شحن الطلب", language),
        // ErrorResponseException.GenerateLocalizedResponse("Your order has been shipped", "تم شحن الطلب", language));
        var deliveryOrder = await _context.DeliveryOrders.FirstOrDefaultAsync(e => e.OrderId == order.Id);
        if (deliveryOrder != null)
        {
            _context.DeliveryOrders.Remove(deliveryOrder);
            await _context.SaveChangesAsync();
        }
        var delivery = await _repositoryWrapper.User.Get(x => x.Id == order.DeliveryId);
        Wallet deliveryWallet = new Wallet();
        if (delivery != null)
        {
            var wallet = await _repositoryWrapper.Wallet.Get(x => x.WalletOwnerId == delivery.Id);
            wallet.Balance += order.TotalPrice;
            await _repositoryWrapper.Wallet.Update(wallet);
            deliveryWallet = wallet;
        }
        var transaction = new Transaction
        {
            Amount = order.TotalPrice,
            CreationDate= DateTime.Now,
            Description =$"Order {order.OrderNumber} Delivered",
            TransactionType = TransactionType.FromCustomerToDelegator,
            FromWalletId = null,
            ToWalletId = deliveryWallet.Id,
        };
        await _repositoryWrapper.Transaction.Add(transaction);

        return (
            ErrorResponseException.GenerateLocalizedResponse("The order has been delivered", "تم توصيل الطلب", language),
            null);

    }

    public async Task<(string? done, string? error)> PickedUp(Guid id, Guid userId, string language)
    {
       
        var order = await _repositoryWrapper.Order.Get(x => x.Id == id, i => i.AsNoTracking().Include(s => s.OrderItem));
        if (order == null)
            return (null,
                ErrorResponseException.GenerateLocalizedResponse("Order not found", "الطلب غير موجود", language));
        if(order.OrderStatus!=OrderStatus.Accepted)
            return (null,
                ErrorResponseException.GenerateLocalizedResponse("Order is not accepted", "الطلب ليس مقبول", language));
        order.OrderStatus = OrderStatus.PickedUp;
        order.DateOfPickedUp = DateTime.Now;
        var update = await _repositoryWrapper.Order.Update(order);
        foreach (var orderItem in order.OrderItem)
        {
            if (orderItem.IsPackage)
            {
                var package = await _repositoryWrapper.Package.Get(x => x.Id == orderItem.PackageId, i => i.AsNoTracking().Include(s => s.Items));
                foreach (var packageItem in package.Items)
                {
                    var inventoryItem = await _repositoryWrapper.InventoryItem.Get(x =>
                        x.InventoryId == order.InventoryId && x.ItemId == packageItem.Id);
                    inventoryItem.ReservedQuantity -= orderItem.Quantity;
                    await _repositoryWrapper.InventoryItem.Update(inventoryItem);
                    var item = await _repositoryWrapper.Item.Get(x => x.Id == packageItem.Id);
                    item.ReservedQuantity -= orderItem.Quantity;
                    await _repositoryWrapper.Item.Update(item);
                }
            }
            else
            {
                var inventoryItem = await _repositoryWrapper.InventoryItem.Get(x =>
                    x.InventoryId == order.InventoryId && x.ItemId == orderItem.ItemId);
                inventoryItem.ReservedQuantity -= orderItem.Quantity;
                await _repositoryWrapper.InventoryItem.Update(inventoryItem);
                var item = await _repositoryWrapper.Item.Get(x => x.Id == orderItem.ItemId);
                item.ReservedQuantity -= orderItem.Quantity;
                await _repositoryWrapper.Item.Update(item);
            }
            
               
        }
        
        if (update == null)
            return (null,
                ErrorResponseException.GenerateLocalizedResponse("Error in updating order", "خطأ في تحديث الطلب",
                    language));
       
        
    
        return (
            ErrorResponseException.GenerateLocalizedResponse("The order has been picked up by the delegator", "تم تسليم الطلب للمندوب",
                language),
            null);
    }
    public async Task<(string? done, string? error)> Delivering(Guid id, Guid userId, string language)
    {
        var order = await _repositoryWrapper.Order.Get(x => x.Id == id);
        if (order == null)
            return (null,
                ErrorResponseException.GenerateLocalizedResponse("Order not found", "الطلب غير موجود", language));
        if(order.OrderStatus!=OrderStatus.PickedUp)
            return (null,
                ErrorResponseException.GenerateLocalizedResponse("Order is not preparing for delivery", "الطلب ليس في حالة التوصيل", language));
        if(order.DeliveryId!=userId)
            return (null,
                ErrorResponseException.GenerateLocalizedResponse("You are not allowed to deliver this order", "غير مسموح لك بتوصيل هذا الطلب", language));
        order.OrderStatus = OrderStatus.Delivering;
        order.DateOfDelivering = DateTime.Now;
        var update = await _repositoryWrapper.Order.Update(order);
        var user=await _repositoryWrapper.User.Get(x => x.Id == order.UserId);
        var notificationForm = new Notification
        {
            Title = ErrorResponseException.GenerateLocalizedResponse("Order is being delivered", "الطلب في طريقه لك", user.language.ToString()),
            Description = ErrorResponseException.GenerateLocalizedResponse("Order is being delivered", "الطلب في طريقه لك", user.language.ToString()),
            UserId = order.UserId,
            NotifyFor = order.UserId.ToString(),
        };
        await _repositoryWrapper.Notification.Add(notificationForm);
        //OneSignal.SendNoitications(notificationForm, userId.ToString());
        var oneSignalNotification = new Notification
        {
            Title = ErrorResponseException.GenerateLocalizedResponse("The order is on its way now!", "الطلب في طريقه لك", language),
            Description = ErrorResponseException.GenerateLocalizedResponse("The order is on its way now!", "الطلب في طريقه لك", language),
            UserId = order.UserId,
        };
        OneSignal.SendNoitications(oneSignalNotification, [order.UserId.ToString()], false);
        await _emailService.SendEmailForOrderDelivering(order.Email, order,order.AddFullAddress);
        await _repositoryWrapper.Notification.Add(oneSignalNotification);

        if (update == null)
            return (null,
                ErrorResponseException.GenerateLocalizedResponse("Error in updating order", "خطأ في تحديث الطلب",
                    language));
        return (
            ErrorResponseException.GenerateLocalizedResponse("The order is being delivered", "يتم توصيل الطلب",
                language),
            null);

    }


    public async Task<(string? done, string? error)> Cancel(Guid id, Guid userId, string language)
    {
        bool ReturnQuantityToInv= false;
        var order = await _repositoryWrapper.Order.Get(x => x.Id == id);
        if (order == null)
            return (null,
                ErrorResponseException.GenerateLocalizedResponse("Order not found", "الطلب غير موجود", language));
        if(order.OrderStatus==OrderStatus.Canceled||order.OrderStatus==OrderStatus.Delivered || order.OrderStatus==OrderStatus.Rejected)
            return (null,
                ErrorResponseException.GenerateLocalizedResponse("This Order status can't be canceled", "لا يمكن الغاء هذا الطلب", language));
          
       
        var user=await _repositoryWrapper.User.Get(x => x.Id == userId);
        if (user == null)
            return (null,
                ErrorResponseException.GenerateLocalizedResponse("User not found", "المستخدم غير موجود", language));
        var role = await _repositoryWrapper.Role.Get(x => x.Id == user.RoleId);
        if(order.OrderStatus!=OrderStatus.Pending && role.Name!="Super Admin" && user.InventoryId==null )
            return (null,
                ErrorResponseException.GenerateLocalizedResponse("Order is not pending", "الطلب ليس معلق", language));
        if(order.OrderStatus!=OrderStatus.Pending) ReturnQuantityToInv = true;
        var OldOrderStatus= order.OrderStatus;
        order.OrderStatus = OrderStatus.Canceled;
        order.DateOfCanceled = DateTime.Now;
        
            if (order.UserId != userId &&  role.Name!="Super Admin" && user.InventoryId==null )
                return (null,
                    ErrorResponseException.GenerateLocalizedResponse("You are not authorized to cancel this order",
                        "غير مصرح لك بالغاء هذا الطلب", language));
          
        
        var orderUser=await _repositoryWrapper.User.Get(u=>u.Id==order.UserId);
        var update = await _repositoryWrapper.Order.Update(order);
        
        //OneSignal.SendNoitications(notificationForm, userId.ToString());
        var oneSignalNotification = new Notification
        {
            Title = ErrorResponseException.GenerateLocalizedResponse("Order Canceled", "تم الغاء الطلب", orderUser.language.ToString()),
            Description = ErrorResponseException.GenerateLocalizedResponse("Order Canceled", "تم الغاء الطلب", orderUser.language.ToString()),
            UserId = order.UserId,
            
        };
        OneSignal.SendNoitications(oneSignalNotification, [order.UserId.ToString()], false);
        await _repositoryWrapper.Notification.Add(oneSignalNotification);

        if (update == null)
            return (null,
                ErrorResponseException.GenerateLocalizedResponse("Error in updating order", "خطأ في تحديث الطلب",
                    language));
        if (ReturnQuantityToInv)
        {
            var orderItems = await _repositoryWrapper.OrderItem.GetAll(x => x.OrderId == id);
            foreach (var orderItem in orderItems.data)
            {
                if (orderItem.IsPackage)
                {
                    var package = await _repositoryWrapper.Package.Get(x => x.Id == orderItem.PackageId,
                        i => i.Include(s => s.Items));
                    if (package == null)
                        continue;
                    foreach (var item in package.Items)
                    {
                        var InventoryItem = await _repositoryWrapper.InventoryItem.Get(x =>
                            x.InventoryId == order.InventoryId && x.ItemId == item.Id);
                        item.AvailableQuantity += orderItem.Quantity;
                        InventoryItem.AvailableQuantity += orderItem.Quantity;
                        if (OldOrderStatus == OrderStatus.Accepted)
                        {
                            InventoryItem.ReservedQuantity -= orderItem.Quantity;
                            item.ReservedQuantity -= orderItem.Quantity;
                        }

                        await _repositoryWrapper.InventoryItem.Update(InventoryItem);
                        await _repositoryWrapper.Item.Update(item);
                       
                    }
                }
                else
                {
                    var item = await _repositoryWrapper.Item.Get(x => x.Id == orderItem.ItemId);
                    if (item == null)
                       continue;
                    var InventoryItem = await _repositoryWrapper.InventoryItem.Get(x =>
                        x.InventoryId == order.InventoryId && x.ItemId == item.Id);
                    item.AvailableQuantity += orderItem.Quantity;
                    InventoryItem.AvailableQuantity += orderItem.Quantity;
                    if (OldOrderStatus == OrderStatus.Accepted)
                    {
                        InventoryItem.ReservedQuantity -= orderItem.Quantity;
                        item.ReservedQuantity -= orderItem.Quantity;
                    }
                    await _repositoryWrapper.InventoryItem.Update(InventoryItem);
                    await _repositoryWrapper.Item.Update(item);
                }
            }
        }


        return (
            ErrorResponseException.GenerateLocalizedResponse("The order has been canceled", "تم الغاء الطلب", language),
            null);

    }

    public async Task<(string? done, string? error)> Reject(Guid id, Guid userId, string language)
    {
        var order = await _repositoryWrapper.Order.Get(x => x.Id == id);
        if (order == null)
            return (null,
                ErrorResponseException.GenerateLocalizedResponse("Order not found", "الطلب غير موجود", language));
        if(order.OrderStatus!=OrderStatus.Pending)
            return (null,
                ErrorResponseException.GenerateLocalizedResponse("Order is not pending", "الطلب ليس معلق", language));
        order.OrderStatus = OrderStatus.Rejected;
        order.DateOfRejected = DateTime.Now;

        var update = await _repositoryWrapper.Order.Update(order);
        if (update == null)
            return (null,
                ErrorResponseException.GenerateLocalizedResponse("Error in updating order", "خطأ في تحديث الطلب",
                    language));
        await _emailService.SendEmailForRejectedOrder(order.Email, order,order.AddFullAddress);
        var user=await _repositoryWrapper.User.Get(x => x.Id == order.UserId);
        
        var notificationForm = new Notification
        {
            Title = ErrorResponseException.GenerateLocalizedResponse("The order has been rejected", "تم رفض الطلب", user.language.ToString()),
            Description = ErrorResponseException.GenerateLocalizedResponse("The order has been rejected", "تم رفض الطلب", user.language.ToString()),
            UserId = order.UserId,
            NotifyFor = order.UserId.ToString(),
        };
        await _repositoryWrapper.Notification.Add(notificationForm);
        //OneSignal.SendNoitications(notificationForm, userId.ToString());
        var oneSignalNotification = new Notification
        {
            Title = ErrorResponseException.GenerateLocalizedResponse("The order has been rejected", "تم رفض الطلب", user.language.ToString()),
            Description = ErrorResponseException.GenerateLocalizedResponse("The order has been rejected", "تم رفض الطلب", user.language.ToString()),
            UserId = order.UserId,
        };
        OneSignal.SendNoitications(oneSignalNotification, [order.UserId.ToString()], false);
        await _repositoryWrapper.Notification.Add(oneSignalNotification);
        

        return (
            ErrorResponseException.GenerateLocalizedResponse("The order has been rejected", "تم رفض الطلب", language),
            null);

    }

    public async Task<(string? done, string? error)> Rating(Guid id, Guid userId, RatingOrderForm ratingOrderForm,
        string language)
    {
        if (ratingOrderForm.Rating > 5 || ratingOrderForm.Rating < 0)
            return (null,
                ErrorResponseException.GenerateLocalizedResponse("Rating must be between 0 and 5",
                    "يجب ان يكون التقييم بين 0 و 5", language));
        var order = await _repositoryWrapper.Order.Get(x => x.Id == id);
        if (order == null)
            return (null,
                ErrorResponseException.GenerateLocalizedResponse("Order not found", "الطلب غير موجود", language));
        order.Rating = ratingOrderForm.Rating;
        var update = await _repositoryWrapper.Order.Update(order);
        if (update == null)
            return (null,
                ErrorResponseException.GenerateLocalizedResponse("Error in updating order", "خطأ في تحديث الطلب",
                    language));
        return (
            ErrorResponseException.GenerateLocalizedResponse("Thank you for your rating", "شكرا لتقييمك للطلب",
                language), null);

    }

    public async Task<(OrderDto? order, string? error)> Delete(Guid id, string language)
    {
        var order = await _repositoryWrapper.Order.Get(x => x.Id == id);
        if (order == null)
            return (null,
                ErrorResponseException.GenerateLocalizedResponse("Order not found", "الطلب غير موجود", language));
        var delete = await _repositoryWrapper.Order.SoftDelete(id);
        if (delete == null)
            return (null,
                ErrorResponseException.GenerateLocalizedResponse("Error in deleting order", "خطأ في حذف الطلب",
                    language));
        return (_mapper.Map<OrderDto>(order), null);
    }

    public async Task<(List<OrderDto> order, int? totalCount, string?error)> GetMyOrders(MyOrderFilter filter,
        Guid userId, string language)
    {
        var user = await _repositoryWrapper.User.Get(x => x.Id == userId);
        if (user == null)
            return (null, null,
                ErrorResponseException.GenerateLocalizedResponse("User not found", "المستخدم غير موجود", language));
        var orders = await _repositoryWrapper.Order.GetAll<OrderDto>(x =>
            (x.UserId == userId) &&
            (filter.StartDate == null || (x.OrderDate > filter.StartDate && x.OrderDate < filter.EndDate)) &&
            (filter.OrderStatus == null || x.OrderStatus == filter.OrderStatus) &&
            (filter.Note == null || x.Note.Contains(filter.Note)) &&
            (filter.OrderNumber == null || x.OrderNumber == filter.OrderNumber) &&
            (filter.AddressId == null || x.AddId == filter.AddressId) &&
            (filter.Rating == null || x.Rating >= filter.Rating)
            , filter.PageNumber, filter.PageSize);        
        foreach (var order in orders.data)
        {
            foreach (var orderitemdto in order.OrderItemDto)
            {
                var orderitem = await _repositoryWrapper.OrderItem.Get(x => x.Id == orderitemdto.Id);
                if (orderitem.IsPackage)
                {
                    var package = await _repositoryWrapper.Package.Get(x => x.Id == orderitem.PackageId);
                    if(package!=null)
                    orderitemdto.Name =
                        ErrorResponseException.GenerateLocalizedResponse(package.Name, package.ArName, language);
                }
                else
                {
                    var item = await _repositoryWrapper.Item.Get(x => x.Id == orderitem.ItemId);
                    if(item!=null)
                    orderitemdto.Name =
                        ErrorResponseException.GenerateLocalizedResponse(item.Name, item.ArName, language);
                }
            }

            var governorate = await _repositoryWrapper.Governorate.Get(x => x.Id == order.GovernorateId);
            if (governorate != null)
                order.GovernorateName =
                    ErrorResponseException.GenerateLocalizedResponse(governorate.Name, governorate.ArName, language);
            var inventory = await _repositoryWrapper.Inventory.Get(x => x.Id == order.InventoryId);
            if (inventory != null)
                order.InventoryName = ErrorResponseException.GenerateLocalizedResponse(inventory.Name, inventory.ArName, language);
        }



        return (orders.data, orders.totalCount, null);
    }

    public async Task<OrderStatisticsDto> GetOrderStatistics(OrderStatisticsFilter filter, string language)
    {
        var allOrdersResult = await _repositoryWrapper.Order.GetAll();
        var allOrders = allOrdersResult.data;

        /*if (filter.InventoryId != null)
        {
            allOrders = allOrders.Where(o => o.OrderItem.Any(oi => oi.Item.InventoryId == filter.InventoryId)).ToList();
        }*/

        if (filter.CategoryId != null)
        {
            allOrders = allOrders.Where(o => o.OrderItem.Any(oi => oi.Item.CategoryId == filter.CategoryId)).ToList();
        }

        if (filter.OrderStatus != null)
        {
            allOrders = allOrders.Where(o => o.OrderStatus == filter.OrderStatus).ToList();
        }

        if (filter.StartDate != null)
        {
            allOrders = allOrders.Where(o => o.OrderDate >= filter.StartDate).ToList();
        }

        if (filter.EndDate != null)
        {
            allOrders = allOrders.Where(o => o.OrderDate <= filter.EndDate).ToList();
        }

        var totalOrders = allOrders.Count;
        var acceptedOrders = allOrders.Count(o => o.OrderStatus == OrderStatus.Accepted);
        var rejectedOrders = allOrders.Count(o => o.OrderStatus == OrderStatus.Rejected);
        var pendingOrders = allOrders.Count(o => o.OrderStatus == OrderStatus.Pending);

        return new OrderStatisticsDto
        {
            TotalOrders = totalOrders,
            AcceptedOrders = acceptedOrders,
            RejectedOrders = rejectedOrders,
            PendingOrders = pendingOrders,
        };
    }

    public async Task<FinancialReport> CreateFinancialReport()
    {
        // Step 1: Gather Necessary Data
        var allItems = (await _repositoryWrapper.Item.GetAll()).data.ToList();
        var allOrderItems = (await _repositoryWrapper.OrderItem.GetAll()).data.ToList();

        // Fetch Category, Inventory, and Governorate from the repository
        var allCategories = (await _repositoryWrapper.Category.GetAll()).data.ToList();
        var allInventories = (await _repositoryWrapper.Inventory.GetAll()).data.ToList();
        var allGovernorates = (await _repositoryWrapper.Governorate.GetAll()).data.ToList();

        // Step 2: Organize the Data
        var salesTransactions = allOrderItems.GroupBy(orderItem => orderItem.ItemId)
            .ToDictionary(group => group.Key, group => group.ToList());

        decimal totalSales = 0;
        decimal totalProfit = 0;
        int totalItemsSold = 0;

        ItemDto bestSellingItemByCategory = null;
        ItemDto bestSellingItemByInventory = null;
        ItemDto bestSellingItemByGovernorate = null;

        foreach (var item in allItems)
        {
            int itemSales = salesTransactions.TryGetValue(item.Id, out var transactions)
                ? transactions.Sum(t => t.Quantity)
                : 0;
            totalItemsSold += itemSales;

            if (item.Category != null &&
                (bestSellingItemByCategory == null || itemSales >= bestSellingItemByCategory.AvailableQuantity))
            {
                bestSellingItemByCategory = _mapper.Map<ItemDto>(item);
                bestSellingItemByCategory.CategoryName = item.Category.Name;
            }

            /* if (item.Inventory != null && (bestSellingItemByInventory == null || itemSales >= bestSellingItemByInventory.Quantity))
             {
                 bestSellingItemByInventory = _mapper.Map<ItemDto>(item);
                 bestSellingItemByInventory.InventoryName = item.Inventory.Name;
             }

             if (item.Inventory != null && item.Inventory.Governorate != null && (bestSellingItemByGovernorate == null || itemSales >= bestSellingItemByGovernorate.Quantity))
             {
                 bestSellingItemByGovernorate = _mapper.Map<ItemDto>(item);
                 bestSellingItemByGovernorate.GovernorateName = item.Inventory.Governorate.Name;
             }*/

            if (transactions != null)
            {
                foreach (var transaction in transactions)
                {
                    totalSales += transaction.Quantity * (decimal)item.Price;
                    totalProfit += transaction.Quantity *
                                   ((decimal)item.Price - (decimal)item.Price);
                }
            }
        }

        var report = new FinancialReport
        {
            TotalSales = totalSales,
            TotalProfit = totalProfit,
            TotalItemsSold = totalItemsSold,
            BestCategorySellingItem = bestSellingItemByCategory!,
            BestInventorySellingItem = bestSellingItemByInventory!,
            BestGovernorateSellingItem = bestSellingItemByGovernorate!,
        };

        return report;
    }

    public async Task<(OrderDto? order, string? error)> CreateOrderByCashier(CashierOrderFormDto form, Guid userId, string language)
    {
        var user = await _repositoryWrapper.User.Get(e => e.Id == userId);
        if (user == null)
            return (null,
                ErrorResponseException.GenerateLocalizedResponse("User not found", "لم يتم العثور على المستخدم", language));

        var inventory = await _context.Inventorys.Where(e => e.Id == user.InventoryId).FirstOrDefaultAsync();
        if (inventory == null)
            return (null,
                ErrorResponseException.GenerateLocalizedResponse("You don't have an inventory", "أنت لا تمتلك مخزن",
                    language));
        string? fullName = null;
        string? phoneNumber = null;
        CashierCustomer? customer = null;
        if(form.CashierCustomerId!=null)
        {
            var cashierCustomer = await _repositoryWrapper.CashierCustomer.Get(e => e.Id == form.CashierCustomerId);
            if (cashierCustomer == null)
                return (null,
                    ErrorResponseException.GenerateLocalizedResponse("Cashier Customer not found", "لم يتم العثور على العميل", language));
            fullName = cashierCustomer.FullName;
            phoneNumber = cashierCustomer.phoneNumber;
            customer = cashierCustomer;
        }
        else
        {
            if(form.FullName==null || form.PhoneNumber==null)
                return (null,
                    ErrorResponseException.GenerateLocalizedResponse("Full Name and Phone Number are required", "الاسم الكامل ورقم الهاتف مطلوبان", language));
            customer = new CashierCustomer()
            {
                FullName = form.FullName,
                phoneNumber = form.PhoneNumber,
            };
            await _repositoryWrapper.CashierCustomer.Add(customer);
            
        }
        if(form.FullName!=null) fullName = form.FullName;
        if(form.PhoneNumber!=null) phoneNumber = form.PhoneNumber;
        

        var order = _mapper.Map<Order>(form);
        order.CashierId = userId;
        order.OrderStatus = OrderStatus.Delivered;
        order.OrderNumber = GenerateOrderNumber();
        order.OrderItem = new List<OrderItem>();
        order.InventoryId = user.InventoryId;
        order.OrderDate = DateTime.Now;
        order.DateOfDelivered = DateTime.Now;
        order.FullName = fullName;
        order.PhoneNumber = phoneNumber;
        order.IsCashierOrder = true;
        order.IsCashierOrderCompleted = false;
        order.CashierCustomerId = customer.Id;
        
        

        decimal totalPrice = 0;

        foreach (var itemForm in form.items)
        {
            var item = await _context.Items.FirstOrDefaultAsync(e => e.Id == itemForm.ItemId);
            var package = await _context.Packages.Include(p=>p.Items)
                .FirstOrDefaultAsync(e => e.Id == itemForm.ItemId);
            
            if (item == null && package == null)
                return (null,
                    ErrorResponseException.GenerateLocalizedResponse(
                        "Item or package not found",
                        "احد المنتجات غير موجودة", language));

            if (item != null)
            {
                if (!item.IsActive)
                    return (null,
                        ErrorResponseException.GenerateLocalizedResponse(
                            $"The item {item.Name} is not active , please remove it from the cart ",
                            $"العنصر {item.ArName} غير متاح", language));
                var InventoryItem = await _context.InventoryItems.FirstOrDefaultAsync(e =>
                    e.InventoryId == user.InventoryId && e.ItemId == item.Id);
                if (InventoryItem.AvailableQuantity < itemForm.Quantity)
                    return (null,
                        ErrorResponseException.GenerateLocalizedResponse(
                            $"The quantity for '{item.Name}' is not available ", $"الكمية غير متوفرة ل{item.ArName}",
                            language));
                var date=DateTime.Now;
                var sale = await _repositoryWrapper.Sale.Get(s =>
                    s.ItemId == item.Id && date >= s.StartDate && date <= s.EndDate);
                if (sale != null)
                {
                    item.Price = sale.SalePrice;
                }
                
                totalPrice += (decimal)item.Price*itemForm.Quantity;
                order.OrderItem.Add(new OrderItem()
                {
                    OrderId = order.Id,
                    ItemId = item.Id,
                    Quantity = itemForm.Quantity,
                });
            }
            else
            {
                if (!package.IsActive)
                    return (null,
                        ErrorResponseException.GenerateLocalizedResponse("Package is not active", "الحزمة غير متاحة",
                            language));
                foreach (var packageItem in package.Items)
                {
                    if (!packageItem.IsActive) continue;
                    var InventoryItem = await _context.InventoryItems.FirstOrDefaultAsync(e =>
                        e.InventoryId == user.InventoryId && e.ItemId == packageItem.Id);
                    if (InventoryItem.AvailableQuantity < itemForm.Quantity)
                        return (null,
                            ErrorResponseException.GenerateLocalizedResponse(
                                $"The quantity for '{package.Name}' is not available ",
                                $"الكمية غير متوفرة ل{package.ArName}", language));
                    
                    totalPrice += itemForm.Quantity * (decimal)packageItem.Price;
                }
                order.OrderItem.Add(new OrderItem()
                {
                    PackageId = itemForm.ItemId,
                    OrderId = order.Id,
                    Quantity = itemForm.Quantity,
                });
            }
        }
        var oldTotalPrice = totalPrice;

        if (form.discount != null)
        {
            if(form.IsPercentage)
                totalPrice =   ((100 -(decimal) form.discount) / 100) * totalPrice;
            else totalPrice -= (decimal)form.discount;
            
        }
        order.CouponDiscount = oldTotalPrice - totalPrice;
        
        order.CashierOrderLogs.Add(new CashierOrderLog()
        {
            OrderId = order.Id,
            Date = DateTime.Now,
            PaidPrice = 0,
            TotalPaidPrice = 0,
            RemainingPrice = totalPrice
        });
        order.RemainingPrice = totalPrice;
        order.TotalPrice = totalPrice;
        
      
        
     

        try
        {
            await _context.Orders.AddAsync(order);
            await _context.SaveChangesAsync();
        }
        catch (Exception e)
        {
            return (null,
                ErrorResponseException.GenerateLocalizedResponse("Error in Creating a Order", "خطأ في انشاء الطلب",
                    language));
        }

        foreach (var itemorder in form.items)
        {
            var item = await _context.Items.FirstOrDefaultAsync(e => e.Id == itemorder.ItemId);
            if (item != null)
            {
                var InventoryItem = await _context.InventoryItems.FirstOrDefaultAsync(e =>
                    e.InventoryId == user.InventoryId && e.ItemId == itemorder.ItemId);
                if (InventoryItem == null)
                    return (null,
                        ErrorResponseException.GenerateLocalizedResponse("Item not found in your inventory",
                            "العنصر غير موجود في مخزنك", language));
                InventoryItem.AvailableQuantity -= itemorder.Quantity;
                _context.InventoryItems.Update(InventoryItem);
                item.AvailableQuantity -= itemorder.Quantity;
                _context.Items.Update(item);
                await _context.SaveChangesAsync();
            }
            else
            {
                var package = await _context.Packages.Include(p=>p.Items).FirstOrDefaultAsync(e => e.Id == itemorder.ItemId);
                if (package != null)
                {
                    foreach (var packageItem in package.Items)
                    {
                        var InventoryItem = await _context.InventoryItems.FirstOrDefaultAsync(e =>
                            e.InventoryId == user.InventoryId && e.ItemId == packageItem.Id);
                        if (InventoryItem == null)
                            return (null,
                                ErrorResponseException.GenerateLocalizedResponse("Item not found in your inventory",
                                    "العنصر غير موجود في مخزنك", language));
                        InventoryItem.AvailableQuantity -= itemorder.Quantity;
                        _context.InventoryItems.Update(InventoryItem);
                        packageItem.AvailableQuantity -= itemorder.Quantity;
                        _context.Items.Update(packageItem);
                        await _context.SaveChangesAsync();
                    }
                }
            
            }
        }
       
        

        var orderDto = await _context.Orders.Where(e => e.Id == order.Id).ProjectTo<OrderDto>(_mapper.ConfigurationProvider).FirstOrDefaultAsync();
        return (orderDto, null);
    }
    public async Task<(OrderDto? order,string? error)>PayCashierOrder(Guid id,decimal paidPrice, Guid userId, string language)
    {
        var user = await _repositoryWrapper.User.Get(e => e.Id == userId);
        
        if (user == null)
            return (null,
                ErrorResponseException.GenerateLocalizedResponse("User not found", "لم يتم العثور على المستخدم", language));
        var inventory = await _repositoryWrapper.Inventory.Get(e => e.Id == user.InventoryId);
        if (inventory == null)
            return (null,
                ErrorResponseException.GenerateLocalizedResponse("You don't have an inventory", "أنت لا تمتلك مخزن",
                    language));
        var wallet = await _repositoryWrapper.Wallet.Get(e => e.WalletOwnerId == inventory.Id);
        if (wallet == null)
            return (null,
                ErrorResponseException.GenerateLocalizedResponse("You don't have a wallet", "ليس لديك محفظة",
                    language));
        
        var order = await _context.Orders.FirstOrDefaultAsync(e => e.Id == id);
        if (order == null)
            return (null,
                ErrorResponseException.GenerateLocalizedResponse("Order not found", "الطلب غير موجود", language));
        if (order.OrderStatus != OrderStatus.Delivered)
            return (null,
                ErrorResponseException.GenerateLocalizedResponse("Order is not delivered", "الطلب ليس مسلم", language));
      
        if (order.IsCashierOrderCompleted == true)
            return (null,
                ErrorResponseException.GenerateLocalizedResponse("Order is already paid", "الطلب مدفوع بالفعل",
                    language));
        order.RemainingPrice -= paidPrice;
        order.CashierOrderLogs.Add(new CashierOrderLog()
        {
            OrderId = order.Id,
            Date = DateTime.Now,
            PaidPrice = paidPrice,
            TotalPaidPrice = (decimal)(order.TotalPrice - order.RemainingPrice),
            RemainingPrice = (decimal)order.RemainingPrice
        });
        if (order.RemainingPrice <= 0)
        {
           order.IsCashierOrderCompleted = true;
           order.DateOfCashierOrderCompleted = DateTime.Now;
        }

        _context.Orders.Update(order);
        await _context.SaveChangesAsync();
        var transaction = new Transaction()
        {
            Amount = paidPrice,
            CreationDate = DateTime.Now,
            TransactionType = TransactionType.FromCustomerToCashier,
            FromWalletId = null,
            ToWalletId = wallet.Id,
            Description = $"Order {order.OrderNumber} Payment",
        };
        await _repositoryWrapper.Transaction.Add(transaction);
        var orderDto = await _context.Orders.Where(e => e.Id == order.Id).ProjectTo<OrderDto>(_mapper.ConfigurationProvider).FirstOrDefaultAsync();
        
        return (orderDto, null);
    }
    public async Task<(List<CashierOrderLogDto>? logs,string? error)>GetCashierOrderLog(Guid id, string language)
    {
        var logs = _context.CashierOrderLogs.Where(e => e.OrderId== id).ToList().OrderByDescending(e=>e.Date);
        if (logs == null)
            return (null,
                ErrorResponseException.GenerateLocalizedResponse("logs not found", "السجلات غير موجودة", language));
        var logsDto = _mapper.Map<List<CashierOrderLogDto>>(logs);
        
        return (logsDto, null);
    }
    

    

    private string GenerateOrderNumber()
    {
        // Step 1: Retrieve the current date and format it as yyyyMMdd
        string currentDate = DateTime.Now.ToString("yyyyMMdd");

        // Step 2: Retrieve the current order number from the database
        var orderNumberEntity = _context.RefNumbers.FirstOrDefault();
        if (orderNumberEntity == null)
        {
            // Step 3: If no order number exists, create a new SequentialNumbers entry
            orderNumberEntity = new SequentialNumbers();
            _context.RefNumbers.Add(orderNumberEntity);
        }

        // Step 4: Increment the order number
        orderNumberEntity.LastOrderNumber++;
        _context.SaveChanges();

        // Step 5: Concatenate the formatted date with the order number
        string newOrderNumber = currentDate + orderNumberEntity.LastOrderNumber;

        // Step 6: Return the concatenated order number
        return newOrderNumber;
    }

    private async Task<(decimal,bool IsPercentage,bool IsFreeShipping, string? error)> CheckCoupon(string code, Guid userId,string language)
    {
        var coupon = await _repositoryWrapper.Coupon.Get(x => x.Code == code);
        if (coupon == null)
        {
            return (0,false,false, ErrorResponseException.GenerateLocalizedResponse("Coupon not found", "الكوبون غير موجود", language));
        }

        var couponDto = _mapper.Map<CouponDto>(coupon);

        var now = DateTime.Now;
        if (couponDto.ExpiryDate < now || couponDto.UsageLimit <= couponDto.UsageCount || !couponDto.IsActive)
        {
            return (0,false,false,
                ErrorResponseException.GenerateLocalizedResponse("Coupon is not valid", "الكوبون غير صالح", language));
        }

        var usedCoupon = await _repositoryWrapper.UsedCoupon.Get(x => x.CouponId == couponDto.Id && x.UserId == userId);
        if (usedCoupon != null)
        {
            return (0,false,false,
                ErrorResponseException.GenerateLocalizedResponse("Coupon is already used", "الكوبون مستخدم بالفعل",
                    language));
        }

        if (!couponDto.IsAvailableForAllUsers)
        {
            if (!couponDto.UserIds.Contains(userId))
            {
                return (0,false,false,
                    ErrorResponseException.GenerateLocalizedResponse("Coupon is not available for you",
                        "الكوبون غير متاح لك", language));
            }
        }

        bool IsPercentage = couponDto.IsPercentage;
        bool IsFreeShipping = couponDto.IsFreeShipping;


        return (couponDto.Discount,IsPercentage,IsFreeShipping, null);
    }

    private async Task<(Guid? inventoryId, bool ShowLateWarning)> GetInventoryForItem(
        Guid? addressId, Guid ItemId,
        int? Quantity)
    {
        bool ShowLateWarning = false;
        var address = await _repositoryWrapper.Address.Get(x => x.Id == addressId);
        GeoPoint addressGeoPoint = new GeoPoint
        {
            Latitude = (double)address.Latitude,
            Longitude = (double)address.Longitude
        };
        
        var (Inventories,TotalCount) = await _repositoryWrapper.Inventory.GetAll();
        List<GeoPoint> InventoriesGeoPoints = new List<GeoPoint>();
        foreach (var I in Inventories)
        {
            GeoPoint geoPoint = new GeoPoint
            {
                Latitude = I.Latitude,
                Longitude = I.Longitude
            };
            InventoriesGeoPoints.Add(geoPoint);
        }
        var closestInventoryGeoPoint = GeoUtil.FindClosestPoint(addressGeoPoint, InventoriesGeoPoints);
        var ClosestInventory =
            Inventories.FirstOrDefault(x => x.Latitude == closestInventoryGeoPoint.Latitude && x.Longitude == closestInventoryGeoPoint.Longitude);
        
       var inventoryItem = await _repositoryWrapper.InventoryItem.Get(x =>
           x.InventoryId ==ClosestInventory.Id&& x.ItemId == ItemId);
       var InventoryItems= await _repositoryWrapper.InventoryItem.GetAll(x 
           =>x.GovernorateId==inventoryItem.GovernorateId&&x.ItemId==ItemId);
       var quantityInAllGovInventories = InventoryItems.data.Sum(x => x.AvailableQuantity);
       
       if(quantityInAllGovInventories<Quantity)
          ShowLateWarning = true;
       
       return (ClosestInventory.Id, ShowLateWarning);

    }

    private async Task<decimal> GetDeliveryPrice(Guid? GovernorateId)
    {
        bool IsOuterDelivery = (await _repositoryWrapper.Inventory.Get(x => x.GovernorateId == GovernorateId)) == null;
        var appsetting = await _repositoryWrapper.Appsettings.GetAll();
        var defaultAppSetting = appsetting.data.FirstOrDefault() ?? throw new Exception("App settings not found.");
        var deliveryPrice = IsOuterDelivery ? defaultAppSetting.OtherGovernorateDeliveryPrice : defaultAppSetting.SameGovernorateDeliveryPrice;
        return deliveryPrice;
    }
    public async Task<bool> CheckForChangeOrderStatusPermission(Guid userId, OrderStatus orderStatus)
    {
        var user = await _repositoryWrapper.User.Get(x => x.Id == userId);
        if (user == null)
            return false;
        var role = await _repositoryWrapper.Role.Get(x => x.Id == user.RoleId);
        if (role == null)   
            return false;
        if((role.Name!="Delivery") &&(orderStatus==OrderStatus.Delivering || orderStatus==OrderStatus.Delivered))
            return false;
        if((role.Name=="Delivery") && orderStatus!=OrderStatus.Delivering && orderStatus!=OrderStatus.Delivered)
            return false;
        if (role.Name == "User" && orderStatus != OrderStatus.Canceled)
            return false;
        return true;
    }

    private async Task<bool> CheckOrderLockStatus()
    {
        var appsetting = await _repositoryWrapper.Appsettings.GetAll();
        var appsettings1=appsetting.data.FirstOrDefault();
        if (appsettings1 == null)
            return false;
        return appsettings1.IsOrdersLocked;
    }
}