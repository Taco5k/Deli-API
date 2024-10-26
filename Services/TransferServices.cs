
using AutoMapper;
using Deli.Repository;
using Deli.Services;
using Deli.DATA.DTOs;
using Deli.Entities;
using Deli.Helpers.OneSignal;
using Deli.Interface;
using Microsoft.EntityFrameworkCore;

namespace Deli.Services;


public interface ITransferServices
{
Task<(TransferDto? transfer, string? error)> Create(TransferForm transferForm, Guid userId,string lang);
Task<(List<TransferDto> transfers, int? totalCount, string? error)> GetAll(TransferFilter filter,string lang);
Task<(TransferDto? transfer, string? error)> GetById(Guid id,string lang);
Task<(TransferDto? transfer, string? error)> ApproveTransfer(Guid id , TransferAcceptForm transferUpdate,string lang);
Task<(TransferDto? transfer, string? error)> RejectTransfer(Guid id , string lang);
Task<(TransferDto? transfer, string? error)> CancelTransfer(Guid id , string lang, Guid userId);
Task<(TransferDto? transfer, string? error)> DeliverTransfer(Guid id , string lang, Guid userId,Guid DeliveryGuyId); // Only FromInventory Manager can deliver the transfer
Task<(TransferDto? transfer, string? error)> CompleteTransfer(Guid id , string lang, Guid userId); // Only ToInventory Manager can complete the transfer
Task<(OrderDto? order, string? error)> TransferOrder(Guid orderId,  Guid toInventoryId, string lang);



}

public class TransferServices : ITransferServices
{
    private readonly IMapper _mapper;
    private readonly IRepositoryWrapper _repositoryWrapper;

    public TransferServices(
        IMapper mapper,
        IRepositoryWrapper repositoryWrapper
    )
    {
        _mapper = mapper;
        _repositoryWrapper = repositoryWrapper;
    }


    public async Task<(TransferDto? transfer, string? error)> Create(TransferForm transferForm, Guid userId,
        string lang)
    {
        var user = await _repositoryWrapper.User.GetById(userId);
        if (user == null)
        {
            return (null, "User not found");
        }

        if (transferForm.OrderIds != null)
        {
            List<Order> orders = new List<Order>();
            foreach (var OrderId in transferForm.OrderIds)
            {


                var order = await _repositoryWrapper.Order.Get(o => o.Id == OrderId);
                if (order == null)
                {
                    return (null,
                        ErrorResponseException.GenerateLocalizedResponse("OrderNotFound", "الطلب غير موجود", lang));
                }

                if (order.InventoryId != user.InventoryId)
                    return (null,
                        ErrorResponseException.GenerateLocalizedResponse("OrderNotInUserInventory",
                            "الطلب ليس في مخزنك", lang));
                order.IsRequestedForTransfer = true;
                orders.Add(order);
            }

            foreach (var order in orders)
            {
                await _repositoryWrapper.Order.Update(order);
            }
        }



        foreach (var item in transferForm.ItemOrders)
        {
            var itemEntity = await _repositoryWrapper.Item.Get(i => i.Id == item.ItemId);
            if (itemEntity == null)
            {
                return (null,
                    ErrorResponseException.GenerateLocalizedResponse("ItemNotFound", "العنصر غير موجود", lang));
            }

        }


        var transfer = _mapper.Map<Transfer>(transferForm);
        transfer.UserId = userId;
        if (user.InventoryId !=null) //admin
        {
            transfer.ToInventoryId = user.InventoryId;
            transfer.Status = TransferStatus.Pending;
        }
        else //superadmin
        {
            transfer.ToInventoryId = transferForm.ToInventoryId;
            transfer.FromInventoryId = transferForm.FromInventoryId;
            transfer.Status = TransferStatus.Approved;
        }

        var result = await _repositoryWrapper.Transfer.Add(transfer);
        if (result == null)
        {
            return (null,
                ErrorResponseException.GenerateLocalizedResponse("Failed to Create Transfer Request",
                    "حصل خطا في انشاء طلب المناقلة", lang));
        }
        var superAdminRole=await _repositoryWrapper.Role.Get(r => r.Name == "Super Admin");
        var superAdmins = await _repositoryWrapper.User.GetAll(u => u.RoleId == superAdminRole.Id);
        string[] superAdminIds = superAdmins.data.Select(u => u.Id.ToString()).ToArray();
        var oneSignalNotification = new Notification
        {
            Title = "New Transfer Request",
            Description = "New Transfer Request",
            UserIds = superAdminIds
        };
     
        await _repositoryWrapper.Notification.Add(oneSignalNotification);
        
        OneSignal.SendNoitications(oneSignalNotification, superAdminIds);
        if (transferForm.ToInventoryId != null)
        {
            var adminsToNotify = await _repositoryWrapper.User.GetAll(u => u.InventoryId == transferForm.ToInventoryId);
            string[] adminIds = adminsToNotify.data.Select(u => u.Id.ToString()).ToArray();
            var oneSignalNotification2 = new Notification
            {
                Title = "New Transfer Request To Deliver",
                Description = "New Transfer Request To Deliver",
                UserIds=adminIds
            };
            OneSignal.SendNoitications(oneSignalNotification2, adminIds);
            await _repositoryWrapper.Notification.Add(oneSignalNotification2);
        }
        

        return (_mapper.Map<TransferDto>(result), null);

    }

    public async Task<(List<TransferDto> transfers, int? totalCount, string? error)> GetAll(TransferFilter filter,string lang)
    {
        var result = await _repositoryWrapper.Transfer.GetAll<TransferDto>(t =>
            (filter.Status == null || t.Status == filter.Status) &&
            (filter.Priority == null || t.Priority == filter.Priority) &&
            (filter.ToInventoryId == null || t.ToInventoryId == filter.ToInventoryId) &&
            (filter.FromInventoryId == null || t.FromInventoryId == filter.FromInventoryId) &&
            (filter.UserId == null || t.UserId == filter.UserId)&&
            (filter.DeliveryGuyId == null || t.DeliveryGuyId == filter.DeliveryGuyId)&&
            (filter.InventoryId == null || t.ToInventoryId == filter.InventoryId||t.FromInventoryId==filter.InventoryId),
            
            
            filter.PageNumber, filter.PageSize);
        foreach (var transfer in result.data)
        {
            var FromInventory = await _repositoryWrapper.Inventory.Get(i => i.Id == transfer.FromInventoryId);
            if(FromInventory!=null) transfer.FromInventoryName=ErrorResponseException.GenerateLocalizedResponse(FromInventory.Name, FromInventory.ArName, lang);
            
            var ToInventory = await _repositoryWrapper.Inventory.Get(i => i.Id == transfer.ToInventoryId);
            if(ToInventory!=null) transfer.ToInventoryName=ErrorResponseException.GenerateLocalizedResponse(ToInventory.Name, ToInventory.ArName, lang);
            foreach (var item in transfer.ItemOrders)
            {
                var itemEntity = await _repositoryWrapper.Item.Get(i => i.Id == item.ItemId);
                if (itemEntity != null)
                {   if(itemEntity.Name!=null)
                    item.ItemName =
                        ErrorResponseException.GenerateLocalizedResponse(itemEntity.Name, itemEntity.ArName, lang);
                    if (itemEntity.MainImage != null)
                        item.Image = itemEntity.MainImage;
                }
            }
        }
            
                
            
            
        
           
        return (result.data, result.totalCount, null);
    }

    public async Task<(TransferDto? transfer, string? error)> GetById(Guid id, string lang)
    {
        var result = await _repositoryWrapper.Transfer.Get<TransferDto>(t => t.Id == id);
        if (result == null)
        {
            return (null,
                ErrorResponseException.GenerateLocalizedResponse("Transfer not found", "المناقلة غير موجودة", lang));
        }

        return (result, null);
    }

    public async Task<(TransferDto? transfer, string? error)> ApproveTransfer(Guid id,
        TransferAcceptForm transferUpdate, string lang)
    {
        var transfer = await _repositoryWrapper.Transfer.Get(t => t.Id == id, i => i.Include(i => i.ItemOrders));
        if (transfer == null)
        {
            return (null,
                ErrorResponseException.GenerateLocalizedResponse("Transfer not found", "المناقلة غير موجودة", lang));
        }

        if (transfer.Status != TransferStatus.Pending)
        {
            return (null,
                ErrorResponseException.GenerateLocalizedResponse("Transfer not pending",
                    "المناقلة ليست في حالة الانتظار", lang));
        }

        if (transferUpdate == null || transferUpdate.FromInventoryId == null)
            return (null,
                ErrorResponseException.GenerateLocalizedResponse("FromInventoryId is required",
                    "معرف المخزن  مطلوب", lang));
        if (transferUpdate.ItemOrders != null)
            transfer.ItemOrders = _mapper.Map<List<ItemTransfer>>(transferUpdate.ItemOrders);
        transfer.FromInventoryId = transferUpdate.FromInventoryId;


        transfer.Status = TransferStatus.Approved;
        transfer.DateOfApproval = DateTime.Now;
        var result = await _repositoryWrapper.Transfer.Update(transfer);
        if (result == null)
        {
            return (null,
                ErrorResponseException.GenerateLocalizedResponse("Failed to update Transfer",
                    "حصل خطا في تحديث المناقلة", lang));
        }

        var resultDto = _mapper.Map<TransferDto>(result);
        var ToAdminsToNotify = await _repositoryWrapper.User.GetAll(u => u.InventoryId == result.ToInventoryId);
        string[] ToAdminIds = ToAdminsToNotify.data.Select(u => u.Id.ToString()).ToArray();
        var oneSignalNotification = new Notification
        {
            Title = "Your Transfer Request Has Been  Approved",
            Description = "Your Transfer Request Has Been Approved",
            UserIds = ToAdminIds
        };
        OneSignal.SendNoitications(oneSignalNotification, ToAdminIds);
        await _repositoryWrapper.Notification.Add(oneSignalNotification);
        var FromAdminsToNotify = await _repositoryWrapper.User.GetAll(u => u.InventoryId == result.FromInventoryId);
        string[] FromAdminIds = FromAdminsToNotify.data.Select(u => u.Id.ToString()).ToArray();
        var oneSignalNotification2 = new Notification
        {
            Title = "New Transfer Request To Deliver",
            Description = "New Transfer Request To Deliver",
            UserIds = FromAdminIds
        };
        OneSignal.SendNoitications(oneSignalNotification2, FromAdminIds);
        await _repositoryWrapper.Notification.Add(oneSignalNotification2);
        
        //Todo: Send Notification
        return (resultDto, null);
    }

    public async Task<(TransferDto? transfer, string? error)> RejectTransfer(Guid id, string lang)
    {
        var transfer = await _repositoryWrapper.Transfer.Get(t => t.Id == id);
        if (transfer == null)
        {
            return (null,
                ErrorResponseException.GenerateLocalizedResponse("Transfer not found", "المناقلة غير موجودة", lang));
        }

        if (transfer.Status != TransferStatus.Pending && transfer.Status != TransferStatus.Approved)
        {
            return (null,
                ErrorResponseException.GenerateLocalizedResponse("Transfer not pending",
                    "المناقلة ليست في حالة الانتظار", lang));
        }

        if (transfer.Status == TransferStatus.Pending)
        {
            transfer.Status = TransferStatus.Rejected;
            transfer.DateOfRejection = DateTime.Now;
            var result = await _repositoryWrapper.Transfer.Update(transfer);
            if (result == null)
            {
                return (null,
                    ErrorResponseException.GenerateLocalizedResponse("Failed to update Transfer",
                        "حصل خطا في تحديث المناقلة", lang));
            }

            var resultDto = _mapper.Map<TransferDto>(result);
            var adminsToNotify = await _repositoryWrapper.User.GetAll(u => u.InventoryId == result.ToInventoryId);
            string[] adminIds = adminsToNotify.data.Select(u => u.Id.ToString()).ToArray();
            var oneSignalNotification = new Notification
            {
                Title = "Your Transfer Request Has Been  Rejected",
                Description = "Your Transfer Request Has Been Rejected",
                UserIds = adminIds
            };
            OneSignal.SendNoitications(oneSignalNotification, adminIds);
            await _repositoryWrapper.Notification.Add(oneSignalNotification);
            return (resultDto, null);
        }
        else 
        {
            transfer.Status = TransferStatus.Pending;
            transfer.FromInventoryId=null;
       
            var result = await _repositoryWrapper.Transfer.Update(transfer);
            if (result == null)
            {
                return (null,
                    ErrorResponseException.GenerateLocalizedResponse("Failed to update Transfer",
                        "حصل خطا في تحديث المناقلة", lang));
            }

            var resultDto = _mapper.Map<TransferDto>(result);
            var superAdminRole=await _repositoryWrapper.Role.Get(r => r.Name == "Super Admin");
            var superAdmins = await _repositoryWrapper.User.GetAll(u => u.RoleId == superAdminRole.Id);
            string[] superAdminIds = superAdmins.data.Select(u => u.Id.ToString()).ToArray();
            var oneSignalNotification = new Notification
            {
                Title = "The Inventory Manager Has Rejected The Transfer Request",
                Description = "The Inventory Manager Has Rejected The Transfer Request",
                UserIds = superAdminIds
            };
     
            await _repositoryWrapper.Notification.Add(oneSignalNotification);
        
            OneSignal.SendNoitications(oneSignalNotification, superAdminIds);
            return (resultDto, null);
        }

       
    }

    public async Task<(TransferDto? transfer, string? error)> CancelTransfer(Guid id, string lang, Guid userId)
    {
        var transfer = await _repositoryWrapper.Transfer.Get(t => t.Id == id);
        if (transfer == null)
        {
            return (null,
                ErrorResponseException.GenerateLocalizedResponse("Transfer not found", "المناقلة غير موجودة", lang));
        }

        if (transfer.Status != TransferStatus.Pending)
        {
            return (null,
                ErrorResponseException.GenerateLocalizedResponse("Transfer is not in pending state",
                    "المناقلة ليست في حالة الانتظار", lang));
        }

        if (transfer.UserId != userId)
            return (null,
                ErrorResponseException.GenerateLocalizedResponse("You are not authorized to cancel this transfer",
                    "غير مصرح لك بالغاء هذه المناقلة", lang));



        transfer.Status = TransferStatus.Cancelled;
        transfer.DateOfCancellation = DateTime.Now;
        var result = await _repositoryWrapper.Transfer.Update(transfer);
        if (result == null)
        {
            return (null,
                ErrorResponseException.GenerateLocalizedResponse("Failed to update Transfer",
                    "حصل خطا في تحديث المناقلة", lang));
        }

        var resultDto = _mapper.Map<TransferDto>(result);
        return (resultDto, null);
    }

    public async Task<(TransferDto? transfer, string? error)> DeliverTransfer(Guid id, string lang, Guid userId,
        Guid DeliveryGuyId)
    {
        var transfer = await _repositoryWrapper.Transfer.Get(t => t.Id == id, i => i.Include(i => i.ItemOrders));
        if (transfer == null)
        {
            return (null,
                ErrorResponseException.GenerateLocalizedResponse("Transfer not found", "المناقلة غير موجودة", lang));
        }

        if (transfer.Status != TransferStatus.Approved)
        {
            return (null,
                ErrorResponseException.GenerateLocalizedResponse("Transfer is not in approved state",
                    "المناقلة ليست في حالة الموافقة", lang));
        }

        var user = await _repositoryWrapper.User.Get(u => u.Id == userId);
        if (user == null)
            return (null,
                ErrorResponseException.GenerateLocalizedResponse("User not found",
                    "المستخدم غير موجود", lang));
        if (transfer.FromInventoryId != user.InventoryId)
            return (null,
                ErrorResponseException.GenerateLocalizedResponse("You are not authorized to deliver this transfer",
                    "غير مصرح لك بتسليم هذه المناقلة", lang));
        var deliveryGuy = await _repositoryWrapper.DeliveryGuy.Get(d => d.Id == DeliveryGuyId);
        if (deliveryGuy == null)
            return (null,
                ErrorResponseException.GenerateLocalizedResponse("DeliveryGuy not found",
                    "المندوب غير موجود", lang));

        transfer.Status = TransferStatus.Delivering;
        transfer.DateOfDelivering = DateTime.Now;
        transfer.DeliveryGuyId = DeliveryGuyId;
        foreach (var itemOrder in transfer.ItemOrders)
        {
            //  var item = await _repositoryWrapper.Item.Get(i => i.Id == itemOrder.ItemId);

            //   if (item == null)
            //   {
            //       return (null,
            //          ErrorResponseException.GenerateLocalizedResponse("Item not found", "العنصر غير موجود", lang));
            //  }


            var inventoryItem = await _repositoryWrapper.InventoryItem.Get(i =>
                i.InventoryId == transfer.FromInventoryId && i.ItemId == itemOrder.ItemId);
            if (inventoryItem == null || inventoryItem.AvailableQuantity < itemOrder.Quantity)
            {
                return (null,
                    ErrorResponseException.GenerateLocalizedResponse("Requested quantity not available in inventory",
                        "الكمية المطلوبة غير متوفرة في المخزن", lang));
            }

            inventoryItem.AvailableQuantity -= itemOrder.Quantity;
            var resultInventoryItem = await _repositoryWrapper.InventoryItem.Update(inventoryItem);
            if (resultInventoryItem == null)
                return (null,
                    ErrorResponseException.GenerateLocalizedResponse("Failed to update Inventory Item",
                        "حصل خطا في تحديث العنصر في المخزن", lang));
        }

        var result = await _repositoryWrapper.Transfer.Update(transfer);
        if (result == null)
        {
            return (null,
                ErrorResponseException.GenerateLocalizedResponse("Failed to update Transfer",
                    "حصل خطا في تحديث المناقلة", lang));
        }

        var resultDto = _mapper.Map<TransferDto>(result);
        var ToAdminsToNotify = await _repositoryWrapper.User.GetAll(u => u.InventoryId == result.ToInventoryId);
        string[] ToAdminIds = ToAdminsToNotify.data.Select(u => u.Id.ToString()).ToArray();
        var oneSignalNotification = new Notification
        {
            Title = "Your Transfer Request Is Being Delivered And Is On The Way",
            Description = "Your Transfer Request Is Being Delivered And Is On The Way",
            UserIds = ToAdminIds
        };
        OneSignal.SendNoitications(oneSignalNotification, ToAdminIds);
        await _repositoryWrapper.Notification.Add(oneSignalNotification);
        
        return (resultDto, null);
    }

    public async Task<(TransferDto? transfer, string? error)> CompleteTransfer(Guid id, string lang, Guid userId)
    {
        var transfer = await _repositoryWrapper.Transfer.Get(t => t.Id == id, i => i.Include(i => i.ItemOrders));
        if (transfer == null)
        {
            return (null,
                ErrorResponseException.GenerateLocalizedResponse("Transfer not found", "المناقلة غير موجودة", lang));
        }

        if (transfer.Status != TransferStatus.Delivering)
        {
            return (null,
                ErrorResponseException.GenerateLocalizedResponse("Transfer is not in delivering state",
                    "المناقلة ليست في حالة التسليم", lang));
        }

        var user = await _repositoryWrapper.User.Get(u => u.Id == userId);
        if (user == null)
            return (null,
                ErrorResponseException.GenerateLocalizedResponse("User not found",
                    "المستخدم غير موجود", lang));
        if (transfer.ToInventoryId != user.InventoryId)
            return (null,
                ErrorResponseException.GenerateLocalizedResponse("You are not authorized to complete this transfer",
                    "غير مصرح لك باكمال هذه المناقلة", lang));

        transfer.Status = TransferStatus.Completed;
        transfer.DateOfCompletion = DateTime.Now;
        foreach (var itemOrder in transfer.ItemOrders)
        {
            var item = await _repositoryWrapper.Item.Get(i => i.Id == itemOrder.ItemId);
            if (item == null)
            {
                return (null,
                    ErrorResponseException.GenerateLocalizedResponse("Item not found", "العنصر غير موجود", lang));
            }

            var inventoryItem = await _repositoryWrapper.InventoryItem.Get(i =>
                i.InventoryId == transfer.ToInventoryId && i.ItemId == itemOrder.ItemId);
            if (inventoryItem == null) // Add item to inventory if not exist
            {
                inventoryItem = new InventoryItem
                {
                    InventoryId = (Guid)transfer.ToInventoryId,
                    ItemId = (Guid)itemOrder.ItemId,
                    AvailableQuantity = itemOrder.Quantity
                };
                var resultInventoryItem = await _repositoryWrapper.InventoryItem.Add(inventoryItem);
            }
            else
            {
                inventoryItem.AvailableQuantity += itemOrder.Quantity;
                var resultInventoryItem = await _repositoryWrapper.InventoryItem.Update(inventoryItem);
            }
        }

        transfer.Status = TransferStatus.Completed;
        var result = await _repositoryWrapper.Transfer.Update(transfer);
        if (result == null)
        {
            return (null,
                ErrorResponseException.GenerateLocalizedResponse("Failed to update Transfer",
                    "حصل خطا في تحديث المناقلة", lang));
        }
        var superAdminRole=await _repositoryWrapper.Role.Get(r => r.Name == "Super Admin");
        var superAdmins = await _repositoryWrapper.User.GetAll(u => u.RoleId == superAdminRole.Id);
        string[] superAdminIds = superAdmins.data.Select(u => u.Id.ToString()).ToArray();
        
        var oneSignalNotification = new Notification
        {
            Title = "Transfer Request Has Been Completed",
            Description = "Transfer Request Has Been Completed",
            UserIds=superAdminIds
        };
        
        OneSignal.SendNoitications(oneSignalNotification, superAdminIds);
        await _repositoryWrapper.Notification.Add(oneSignalNotification);

        return (_mapper.Map<TransferDto>(result), null);
    }
    public async Task<(OrderDto? order, string? error)> TransferOrder(Guid orderId, Guid toInventoryId, string lang)
    {
        var order = await _repositoryWrapper.Order.Get(o => o.Id == orderId);
        if (order == null)
        {
            return (null,
                ErrorResponseException.GenerateLocalizedResponse("Order not found", "الطلب غير موجود", lang));
        }
        if(order.OrderStatus!=OrderStatus.Pending)
            return (null,
                ErrorResponseException.GenerateLocalizedResponse("Order is not in pending state",
                    "الطلب ليس في حالة الانتظار", lang));
        var fromInvetoryId = order.InventoryId;
        order.InventoryId = toInventoryId;
        var result = await _repositoryWrapper.Order.Update(order);
        if (result == null)
        {
            return (null,
                ErrorResponseException.GenerateLocalizedResponse("Failed to update Order",
                    "حصل خطا في تحديث الطلب", lang));
        }
        var ToAdminsToNotify = await _repositoryWrapper.User.GetAll(u => u.InventoryId == toInventoryId);
        string[] ToAdminIds = ToAdminsToNotify.data.Select(u => u.Id.ToString()).ToArray();
        var oneSignalNotification = new Notification
        {
            Title = $"New Order {order.OrderNumber} Has Been Transferred To Your Inventory",
            Description = $"New Order {order.OrderNumber} Has Been Transferred To Your Inventory",
            UserIds = ToAdminIds
        };
        OneSignal.SendNoitications(oneSignalNotification, ToAdminIds);
        await _repositoryWrapper.Notification.Add(oneSignalNotification);
        var FromAdminsToNotify = await _repositoryWrapper.User.GetAll(u => u.InventoryId == fromInvetoryId);
        string[] FromAdminIds = FromAdminsToNotify.data.Select(u => u.Id.ToString()).ToArray();
        oneSignalNotification = new Notification
        {
            Title = $"Your Order{order.OrderNumber} Has Been Transferred To Another Inventory",
            Description = $"Your Order{order.OrderNumber} Has Been Transferred To Another Inventory",
            UserIds = FromAdminIds
        };
        OneSignal.SendNoitications(oneSignalNotification, FromAdminIds);
        await _repositoryWrapper.Notification.Add(oneSignalNotification);
      
        
        
        return (_mapper.Map<OrderDto>(result), null);
        
    }
}
    
