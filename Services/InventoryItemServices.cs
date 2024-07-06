
using AutoMapper;
using Deli.Repository;
using Deli.Services;
using Deli.DATA.DTOs;
using Deli.Entities;
using Deli.Interface;

namespace Deli.Services;


public interface IInventoryItemServices
{
Task<(InventoryItem? inventoryitem, string? error)> Create(InventoryItemForm inventoryitemForm );
Task<(List<InventoryItemDto> inventoryitems, int? totalCount, string? error)> GetAll(InventoryItemFilter filter);
Task<(InventoryItem? inventoryitem, string? error)> Update(Guid id , InventoryItemUpdate inventoryitemUpdate);
Task<(InventoryItem? inventoryitem, string? error)> Delete(Guid id);
}

public class InventoryItemServices : IInventoryItemServices
{
private readonly IMapper _mapper;
private readonly IRepositoryWrapper _repositoryWrapper;

public InventoryItemServices(
    IMapper mapper ,
    IRepositoryWrapper repositoryWrapper
    )
{
    _mapper = mapper;
    _repositoryWrapper = repositoryWrapper;
}
   
   
public async Task<(InventoryItem? inventoryitem, string? error)> Create(InventoryItemForm inventoryitemForm )
{
    throw new NotImplementedException();
      
}

public async Task<(List<InventoryItemDto> inventoryitems, int? totalCount, string? error)> GetAll(InventoryItemFilter filter)
    {
        throw new NotImplementedException();
    }

public async Task<(InventoryItem? inventoryitem, string? error)> Update(Guid id ,InventoryItemUpdate inventoryitemUpdate)
    {
        throw new NotImplementedException();
      
    }

public async Task<(InventoryItem? inventoryitem, string? error)> Delete(Guid id)
    {
        throw new NotImplementedException();
   
    }

}
