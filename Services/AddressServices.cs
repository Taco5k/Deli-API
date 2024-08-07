
using AutoMapper;
using Deli.Repository;
using Deli.Services;
using Deli.DATA.DTOs;
using Deli.Entities;
using Deli.Interface;

namespace Deli.Services;


public interface IAddressServices
{
Task<(Address? address, string? error)> Create(AddressForm addressForm, string language,Guid userId);
Task<(List<AddressDto> addresss, int? totalCount, string? error)> GetAll(AddressFilter filter, string language);
Task<(Address? address, string? error)> Update(Guid id , AddressUpdate addressUpdate, string language,Guid userId);
Task<(Address? address, string? error)> Delete(Guid id, string language);
Task<(AddressDto? address, string? error)> Get(Guid id, string language);
Task<(List<AddressDto>? addresss,int count, string? error)> GetMyAddresses(AddressFilter filter,Guid userId,string language);
}

public class AddressServices : IAddressServices
{
private readonly IMapper _mapper;
private readonly IRepositoryWrapper _repositoryWrapper;

public AddressServices(
    IMapper mapper ,
    IRepositoryWrapper repositoryWrapper
    )
{
    _mapper = mapper;
    _repositoryWrapper = repositoryWrapper;
}
   
   
public async Task<(Address? address, string? error)> Create(AddressForm addressForm, string language ,Guid userId)
{
    var address = _mapper.Map<Address>(addressForm);
    var user = await _repositoryWrapper.User.Get(x => x.Id == userId);
    if (user == null) return (null, ErrorResponseException.GenerateLocalizedResponse("User not found", "لم يتم العثور على المستخدم", language));
    address.UserId = userId;
    var result = await _repositoryWrapper.Address.Add(address);
    
    if (result == null) return (null, ErrorResponseException.GenerateLocalizedResponse("Error in creating Address", "خطأ في إنشاء العنوان", language));
    return (result, null);
}

public async Task<(List<AddressDto> addresss, int? totalCount, string? error)> GetAll(AddressFilter filter, string language)
    {
        var (addresses,totalCount) = await _repositoryWrapper.Address.GetAll<AddressDto>(
            filter.PageNumber,
            filter.PageSize
        );
        if (addresses == null) return (null, null, ErrorResponseException.GenerateLocalizedResponse("Error in getting Addresses", "خطأ في الحصول على العناوين", language));
        foreach (var address in addresses)
        {
            var governorate = await _repositoryWrapper.Governorate.Get(x => x.Id == address.GovernorateId);
            if(governorate!=null)
            
            address.GovernorateName = ErrorResponseException.GenerateLocalizedResponse(governorate.Name, governorate.ArName, language);
            var state = await _repositoryWrapper.State.Get(x => x.Id == address.StateId);
            if(state!=null)
            address.StateName = ErrorResponseException.GenerateLocalizedResponse(state.Name, state.ArName, language);
            
        }
        return (addresses, totalCount, null);
    }
public async Task<(AddressDto? address, string? error)> Get(Guid id, string language)
    {
        var address = await _repositoryWrapper.Address.Get<AddressDto>(x => x.Id == id);
        if (address == null) return (null, ErrorResponseException.GenerateLocalizedResponse("Address not found", "لم يتم العثور على العنوان", language));
        var governorate = await _repositoryWrapper.Governorate.Get(x => x.Id == address.GovernorateId);
        if(governorate!=null) 
        address.GovernorateName = ErrorResponseException.GenerateLocalizedResponse(governorate.Name, governorate.ArName, language);
        var state = await _repositoryWrapper.State.Get(x => x.Id == address.StateId);
        if(state!=null) 
        address.StateName = ErrorResponseException.GenerateLocalizedResponse(state.Name, state.ArName, language);
        return (address, null);
    }

public async Task<(Address? address, string? error)> Update(Guid id ,AddressUpdate addressUpdate, string language,Guid userId)
    {
        var address = await _repositoryWrapper.Address.Get(x => x.Id == id);
        if (address == null) return (null, ErrorResponseException.GenerateLocalizedResponse("Address not found", "لم يتم العثور على العنوان", language));
        if (userId != address.UserId)
            return (null,
                ErrorResponseException.GenerateLocalizedResponse("You are not authorized to update this address",
                    "غير مصرح لك بتحديث هذا العنوان", language));
        
        _mapper.Map(addressUpdate, address);
        var result = await _repositoryWrapper.Address.Update(address);
        if (result == null) return (null, ErrorResponseException.GenerateLocalizedResponse("Error in updating Address", "خطأ في تحديث العنوان", language));
        return (result, null);
    }

public async Task<(Address? address, string? error)> Delete(Guid id, string language)
    {
        var address = await _repositoryWrapper.Address.Get(x => x.Id == id);
        if (address == null) return (null, ErrorResponseException.GenerateLocalizedResponse("Address not found", "لم يتم العثور على العنوان", language));
        var result = await _repositoryWrapper.Address.SoftDelete(id);
        if (result == null) return (null, ErrorResponseException.GenerateLocalizedResponse("Error in deleting Address", "خطأ في حذف العنوان", language));
        return (result, null);
    }
public async Task<(List<AddressDto> addresss,int count, string? error)> GetMyAddresses(AddressFilter filter, Guid userId,string language)
    {
        var (addresss,totalCount) = await _repositoryWrapper.Address.GetAll<AddressDto>(
            x=>(x.UserId == userId)
            ,filter.PageNumber,filter.PageSize);
        if (addresss == null) return (null,0, ErrorResponseException.GenerateLocalizedResponse("Error in getting Addresses", "خطأ في الحصول على العناوين", language));
        foreach (var address in addresss)
        {
            var governorate = await _repositoryWrapper.Governorate.Get(x => x.Id == address.GovernorateId);
            if(governorate!=null)
            
                address.GovernorateName = ErrorResponseException.GenerateLocalizedResponse(governorate.Name, governorate.ArName, language);
            var state = await _repositoryWrapper.State.Get(x => x.Id == address.StateId);
            if(state!=null)
                address.StateName = ErrorResponseException.GenerateLocalizedResponse(state.Name, state.ArName, language);
            
        }
        
        return (addresss,totalCount, null);
    }


}
