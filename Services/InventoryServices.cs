
using AutoMapper;
using Deli.Repository;
using Deli.Services;
using Deli.DATA.DTOs;
using Deli.DATA.DTOs.Item;
using Deli.Entities;
using Deli.Interface;

namespace Deli.Services;


public interface IInventoryServices
{
Task<(Inventory? inventory, string? error)> Create(InventoryForm inventoryForm, string language);

Task<(List<InventoryDto> inventorys, int? totalCount, string? error)> GetAll(InventoryFilter filter, string language);
Task<(InventoryDto? inventory, string? error)> GetById(Guid id, string language);

Task<(Inventory? inventory, string? error)> Update(Guid id , InventoryUpdate inventoryUpdate,string language);
Task<(Inventory? inventory, string? error)> Delete(Guid id, string language);
//Task<(ItemDto? item, string? error)> AddItemToInventory(Guid itemId, int quantity, string language,Guid id);
Task<(ItemDto? item, string? error)> ChangeItemQuantity(Guid itemId, int quantity, string language,Guid userId);
Task<(ItemDto? item, string? error)> RemoveItemFromInventory(Guid itemId, string language,Guid id);


}

public class InventoryServices : IInventoryServices
{
private readonly IMapper _mapper;
private readonly IRepositoryWrapper _repositoryWrapper;

public InventoryServices(
    IMapper mapper ,
    IRepositoryWrapper repositoryWrapper
    )
{
    _mapper = mapper;
    _repositoryWrapper = repositoryWrapper;
}
   
   
public async Task<(Inventory? inventory, string? error)> Create(InventoryForm inventoryForm, string language)
{
    var inventory = _mapper.Map<Inventory>(inventoryForm);
    var governorate = await _repositoryWrapper.Governorate.Get(x => x.Id == inventory.GovernorateId);
    if (governorate == null) return (null, ErrorResponseException.GenerateLocalizedResponse("Governorate not found", "لم يتم العثور على المحافظة", language));
    var result = await _repositoryWrapper.Inventory.Add(inventory);
    if (result == null) return (null, ErrorResponseException.GenerateLocalizedResponse("Error in Creating a Inventory", "خطأ في انشاء المخزن", language));
    var items = await _repositoryWrapper.Item.GetAll();
    foreach (var item in items.data)
    {
        var inventoryItem = new InventoryItem
        {
            ItemId = item.Id,
            InventoryId = result.Id,
            AvailableQuantity = 0,
            GovernorateId = result.GovernorateId
        };
        await _repositoryWrapper.InventoryItem.Add(inventoryItem);
    }
    var wallet = new Wallet
    {
        WalletOwnerId = result.Id,
        WalletName = result.Name,
        Balance = 0,
        walletType = WalletType.Inventory
    };
    await _repositoryWrapper.Wallet.Add(wallet);
    
    return (result, null);
}
public async Task<(InventoryDto? inventory, string? error)> GetById(Guid id, string language)
    {
        var inventory = await _repositoryWrapper.Inventory.Get<InventoryDto>(x => x.Id == id);
        if (inventory == null) return (null, ErrorResponseException.GenerateLocalizedResponse("Inventory not found", "لم يتم العثور على المخزن", language));
        var originalInventory = await _repositoryWrapper.Inventory.Get(x => x.Id == inventory.Id);
        var governorate = await _repositoryWrapper.Governorate.Get(x => x.Id == originalInventory.GovernorateId);
        inventory.Name = ErrorResponseException.GenerateLocalizedResponse(originalInventory.Name, originalInventory.ArName, language);
        inventory.GovernorateName = ErrorResponseException.GenerateLocalizedResponse(governorate.Name, governorate.ArName, language);
        var inventoryItems = await _repositoryWrapper.InventoryItem.GetAll(x => x.InventoryId == inventory.Id);
        inventory.NumberOfItems = inventoryItems.totalCount;
        return (inventory, null);
    }

public async Task<(List<InventoryDto> inventorys, int? totalCount, string? error)> GetAll(InventoryFilter filter, string language)
    {
        var (inventorys,totalCount) = await _repositoryWrapper.Inventory.GetAll<InventoryDto>(
            x => (string.IsNullOrEmpty(filter.Name) || x.Name.Contains(filter.Name))&&
                 (string.IsNullOrEmpty(filter.ArName) || x.ArName.Contains(filter.ArName))&&
                 (filter.InventoryId == null || x.Id == filter.InventoryId),
            filter.PageNumber,
            filter.PageSize
        );
        foreach (var inventory in inventorys)
        {
            var originalInventory = await _repositoryWrapper.Inventory.Get(x => x.Id == inventory.Id);
            var governorate = await _repositoryWrapper.Governorate.Get(x => x.Id == originalInventory.GovernorateId);
            inventory.Name = ErrorResponseException.GenerateLocalizedResponse(originalInventory.Name, originalInventory.ArName, language);
            inventory.GovernorateName = ErrorResponseException.GenerateLocalizedResponse(governorate.Name, governorate.ArName, language);
            var inventoryItems = await _repositoryWrapper.InventoryItem.GetAll(x => x.InventoryId == inventory.Id);
            inventory.NumberOfItems = inventoryItems.totalCount;
        }
        return (inventorys, totalCount, null);
    }

public async Task<(Inventory? inventory, string? error)> Update(Guid id ,InventoryUpdate inventoryUpdate, string language)
    {
        var inventory = await _repositoryWrapper.Inventory.Get(x => x.Id == id);
        if (inventory == null) return (null, ErrorResponseException.GenerateLocalizedResponse("Inventory not found", "لم يتم العثور على المخزن", language));
        _mapper.Map(inventoryUpdate, inventory);
        var result = await _repositoryWrapper.Inventory.Update(inventory);
        if (result == null) return (null, ErrorResponseException.GenerateLocalizedResponse("Error in updating inventory", "خطأ في تحديث المخزن", language));
        return (result, null);
    }

public async Task<(Inventory? inventory, string? error)> Delete(Guid id, string language)
    { //todo delete all invetnoryItems
        var inventory = await _repositoryWrapper.Inventory.Get(x => x.Id == id);
        if (inventory == null) return (null, ErrorResponseException.GenerateLocalizedResponse("Inventory not found", "لم يتم العثور على المخزن", language));
        var result = await _repositoryWrapper.Inventory.SoftDelete(id);
        if (result == null) return (null, ErrorResponseException.GenerateLocalizedResponse("Error in deleting inventory", "خطأ في حذف المخزن", language));
        var inventoryItems = await _repositoryWrapper.InventoryItem.GetAll(x => x.InventoryId == inventory.Id);
        foreach (var inventoryItem in inventoryItems.data)
        {
            await _repositoryWrapper.InventoryItem.SoftDelete(inventoryItem.Id);
            var item = await _repositoryWrapper.Item.Get(x => x.Id == inventoryItem.ItemId);
            item.AvailableQuantity -= inventoryItem.AvailableQuantity;
            await _repositoryWrapper.Item.Update(item);
        }
        return (result, null);
    }
 public async Task<(ItemDto? item, string? error)> AddItemToInventory(Guid itemId, int quantity,
        string language,Guid id)
    {   
        var user = await _repositoryWrapper.User.Get(i => i.Id == id);
        if (user == null)
        {
            return (null,
                ErrorResponseException.GenerateLocalizedResponse("User not found", "لم يتم العثور على المستخدم",
                    language));
        }
       var  inventoryId = user.InventoryId;
        var item = await _repositoryWrapper.Item.Get(i => i.Id == itemId);
        if (item == null)
        {
            return (null,
                ErrorResponseException.GenerateLocalizedResponse("Item not found", "لم يتم العثور على العنصر",
                    language));
        }

        var inventory = await _repositoryWrapper.Inventory.Get(i => i.Id == inventoryId);
        if (inventory == null)
        {
            return (null,
                ErrorResponseException.GenerateLocalizedResponse("Inventory not found", "لم يتم العثور على المخزن",
                    language));
        }
        var inventoryItemExist = await _repositoryWrapper.InventoryItem.Get(i => i.ItemId == itemId && i.InventoryId == inventoryId);
        if (inventoryItemExist == null)
        {
            var inventoryItem = new InventoryItem
            {
                ItemId = itemId,
                InventoryId = inventory.Id,
                AvailableQuantity = quantity,
                GovernorateId = inventory.GovernorateId

            };
           // item.InventoryIds.Add(inventory.Id);
         //   item.InventoryItems.Add(inventoryItem);
         //  await _context.SaveChangesAsync();


            await _repositoryWrapper.InventoryItem.Add(inventoryItem);
        }
        else
        {
            inventoryItemExist.AvailableQuantity += quantity;
            await _repositoryWrapper.InventoryItem.Update(inventoryItemExist);
        }

        item.AvailableQuantity += quantity;
        
         var result = await _repositoryWrapper.Item.Update(item);
        if (result == null)
        {
            return (null,
                ErrorResponseException.GenerateLocalizedResponse("Error in adding item to inventory",
                    "خطأ في اضافة العنصر الى المخزن", language));
        }
        return (_mapper.Map<ItemDto>(result), null);
    }
 public async Task<(ItemDto? item, string? error)> ChangeItemQuantity(Guid itemId, int quantity,
        string language,Guid userId)
    {
        var user = await _repositoryWrapper.User.Get(i => i.Id == userId);
        if (user == null)
        {
            return (null,
                ErrorResponseException.GenerateLocalizedResponse("User not found", "لم يتم العثور على المستخدم",
                    language));
        }
        var  inventoryId = user.InventoryId;
        var item = await _repositoryWrapper.Item.Get(i => i.Id == itemId);
        if (item == null)
        {
            return (null,
                ErrorResponseException.GenerateLocalizedResponse("Item not found", "لم يتم العثور على العنصر",
                    language));
        }

        var inventory = await _repositoryWrapper.Inventory.Get(i => i.Id == inventoryId);
        if (inventory == null)
        {
            return (null,
                ErrorResponseException.GenerateLocalizedResponse("Inventory not found", "لم يتم العثور على المخزن",
                    language));
        }
        var inventoryItemExist = await _repositoryWrapper.InventoryItem.Get(i => i.ItemId == itemId && i.InventoryId == inventoryId);
        if (inventoryItemExist == null)
        {
            return (null,
                ErrorResponseException.GenerateLocalizedResponse("Item not found in inventory", "لم يتم العثور على العنصر في المخزن",
                    language));
        }
        item.AvailableQuantity -= inventoryItemExist.AvailableQuantity;
        inventoryItemExist.AvailableQuantity = quantity;
        item.AvailableQuantity += quantity;
        await _repositoryWrapper.InventoryItem.Update(inventoryItemExist);
        var result = await _repositoryWrapper.Item.Update(item);
        if (result == null)
        {
            return (null,
                ErrorResponseException.GenerateLocalizedResponse("Error in changing item quantity",
                    "خطأ في تغيير كمية العنصر", language));
        }
        return (_mapper.Map<ItemDto>(result), null);
    }
 public async Task<(ItemDto? item, string? error)> RemoveItemFromInventory(Guid itemId,
        string language,Guid id)
    {
        var user = await _repositoryWrapper.User.Get(i => i.Id == id);
        if (user == null)
        {
            return (null,
                ErrorResponseException.GenerateLocalizedResponse("User not found", "لم يتم العثور على المستخدم",
                    language));
        }
        var  inventoryId = user.InventoryId;
        var item = await _repositoryWrapper.Item.Get(i => i.Id == itemId);
        if (item == null)
        {
            return (null,
                ErrorResponseException.GenerateLocalizedResponse("Item not found", "لم يتم العثور على العنصر",
                    language));
        }

        var inventory = await _repositoryWrapper.Inventory.Get(i => i.Id == inventoryId);
        if (inventory == null)
        {
            return (null,
                ErrorResponseException.GenerateLocalizedResponse("Inventory not found", "لم يتم العثور على المخزن",
                    language));
        }
        var inventoryItemExist = await _repositoryWrapper.InventoryItem.Get(i => i.ItemId == itemId && i.InventoryId == inventoryId);
        if (inventoryItemExist == null)
        {
            return (null,
                ErrorResponseException.GenerateLocalizedResponse("Item not found in inventory", "لم يتم العثور على العنصر في المخزن",
                    language));
        }
        item.AvailableQuantity -= inventoryItemExist.AvailableQuantity;
        await _repositoryWrapper.InventoryItem.SoftDelete(inventoryItemExist.Id);
        var result = await _repositoryWrapper.Item.Update(item);
        if (result == null)
        {
            return (null,
                ErrorResponseException.GenerateLocalizedResponse("Error in removing item from inventory",
                    "خطأ في حذف العنصر من المخزن", language));
        }
        return (_mapper.Map<ItemDto>(result), null);
    }

}
