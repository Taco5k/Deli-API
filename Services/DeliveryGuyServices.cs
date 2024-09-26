
using System.Runtime.InteropServices.JavaScript;
using AutoMapper;
using Deli.Repository;
using Deli.Services;
using Deli.DATA.DTOs;
using Deli.Entities;
using Deli.Interface;

namespace Deli.Services;


public interface IDeliveryGuyServices
{
Task<(DeliveryGuy? deliveryguy, string? error)> Create(DeliveryGuyForm deliveryguyForm,string lang );
Task<(List<DeliveryGuyDto> deliveryguys, int? totalCount, string? error)> GetAll(DeliveryGuyFilter filter);
Task<(DeliveryGuy? deliveryguy, string? error)> Update(Guid id , DeliveryGuyUpdate deliveryguyUpdate,string lang);
Task<(DeliveryGuyDto? deliveryguy, string? error)> Delete(Guid id,string lang);
Task<(DeliveryGuyDto? deliveryguy, string? error)> GetById(Guid id,string lang);
}

public class DeliveryGuyServices : IDeliveryGuyServices
{
private readonly IMapper _mapper;
private readonly IRepositoryWrapper _repositoryWrapper;

public DeliveryGuyServices(
    IMapper mapper ,
    IRepositoryWrapper repositoryWrapper
    )
{
    _mapper = mapper;
    _repositoryWrapper = repositoryWrapper;
}
   
   
public async Task<(DeliveryGuy? deliveryguy, string? error)> Create(DeliveryGuyForm deliveryguyForm,string lang)
{
    var vehicleexist = await _repositoryWrapper.Vehicle.Get(x => x.Id == deliveryguyForm.VehicleId);
    if (vehicleexist == null)
    {
        return (null,
            ErrorResponseException.GenerateLocalizedResponse("Vehicle not found",
                "المركبة غير موجودة", lang));
    }
    var deliveryguyexist = await _repositoryWrapper.DeliveryGuy.Get(x => x.PhoneNumber == deliveryguyForm.PhoneNumber);
    if (deliveryguyexist != null)
    {
        return (null,
            ErrorResponseException.GenerateLocalizedResponse("This phonenumber is already used",
                "رقم الهاتف مستخدم بالفعل", lang));
    }

    var deliveryguy = _mapper.Map<DeliveryGuy>(deliveryguyForm);
    var result = await _repositoryWrapper.DeliveryGuy.Add(deliveryguy);
   
    
        vehicleexist.DeliveryGuyId = result.Id;
        vehicleexist.DeliveryGuy= result;
        await _repositoryWrapper.Vehicle.Update(vehicleexist);
    
    
    return (result, null);
      
}

public async Task<(List<DeliveryGuyDto> deliveryguys, int? totalCount, string? error)> GetAll(DeliveryGuyFilter filter)
    {
       var  (deliveryguys,totalCount) = await _repositoryWrapper.DeliveryGuy.GetAll<DeliveryGuyDto>(d=>
              (string.IsNullOrEmpty(filter.FullName) || d.FullName.Contains(filter.FullName)) &&
              (string.IsNullOrEmpty(filter.PhoneNumber) || d.PhoneNumber.Contains(filter.PhoneNumber)),
               
               filter.PageNumber,filter.PageSize);
           return (deliveryguys,totalCount,null);
    }

public async Task<(DeliveryGuy? deliveryguy, string? error)> Update(Guid id ,DeliveryGuyUpdate deliveryguyUpdate,string lang)
    {
        var deliveryguy = await _repositoryWrapper.DeliveryGuy.GetById(id);
        if (deliveryguy == null)
        {
            return (null, ErrorResponseException.GenerateLocalizedResponse("DeliveryGuy not found", "المندوب غير موجود", lang));
        }
        _mapper.Map(deliveryguyUpdate, deliveryguy);
        var result = await _repositoryWrapper.DeliveryGuy.Update(deliveryguy);
        return (result, null);
      
    }         

public async Task<(DeliveryGuyDto? deliveryguy, string? error)> Delete(Guid id, string lang)
    {
      var deliveryguy = await _repositoryWrapper.DeliveryGuy.GetById(id);
      if(deliveryguy == null)
      {
          return (null, ErrorResponseException.GenerateLocalizedResponse("DeliveryGuy not found", "المندوب غير موجود", lang));
      }
      var result = await _repositoryWrapper.DeliveryGuy.SoftDelete(id);
      if(deliveryguy.VehicleId != null)
      {
          var vehicle = await _repositoryWrapper.Vehicle.Get(x => x.Id == deliveryguy.VehicleId);
          vehicle.DeliveryGuyId = null;
          vehicle.DeliveryGuy = null;
          vehicle.IsOwned = false;
          await _repositoryWrapper.Vehicle.Update(vehicle);
      }
      return (_mapper.Map<DeliveryGuyDto>(result) , null);
      
    }
public async Task<(DeliveryGuyDto? deliveryguy, string? error)> GetById(Guid id,string lang)
    {
        var deliveryguy = await _repositoryWrapper.DeliveryGuy.GetById(id);
        if (deliveryguy == null)
        {
            return (null, ErrorResponseException.GenerateLocalizedResponse("DeliveryGuy not found", "المندوب غير موجود", lang));
        }
        return (_mapper.Map<DeliveryGuyDto>(deliveryguy), null);
    }

}
