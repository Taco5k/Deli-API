
using AutoMapper;
using Deli.Repository;
using Deli.Services;
using Deli.DATA.DTOs;
using Deli.Entities;
using Deli.Interface;

namespace Deli.Services;


public interface IShareHolderServices
{
Task<(ShareHolderDto? shareholder, string? error)> Create(ShareHolderForm shareholderForm,string language );
Task<(List<ShareHolderDto> shareholders, int? totalCount, string? error)> GetAll(ShareHolderFilter filter);
Task<(ShareHolderDto? shareholder, string? error)> GetById(Guid id,string language);
Task<(ShareHolderDto? shareholder, string? error)> Update(Guid id , ShareHolderUpdate shareholderUpdate,string language);
Task<(ShareHolderDto? shareholder, string? error)> Delete(Guid id,string language);
}

public class ShareHolderServices : IShareHolderServices
{
private readonly IMapper _mapper;
private readonly IRepositoryWrapper _repositoryWrapper;

public ShareHolderServices(
    IMapper mapper ,
    IRepositoryWrapper repositoryWrapper
    )
{
    _mapper = mapper;
    _repositoryWrapper = repositoryWrapper;
}
   
   
public async Task<(ShareHolderDto? shareholder, string? error)> Create(ShareHolderForm shareholderForm,string language)
{   
    var shareholderexist = await _repositoryWrapper.ShareHolder.Get(x => x.PhoneNumber == shareholderForm.PhoneNumber);
    if (shareholderexist != null)
    {
        return (null,ErrorResponseException.GenerateLocalizedResponse("ShareholderExist","يوجد مساهم بنفس الرقم",language));
    }
    
    var shareholder = _mapper.Map<ShareHolder>(shareholderForm);
   await _repositoryWrapper.ShareHolder.Add(shareholder);
   var wallet = new Wallet
   {
      WalletOwnerId = shareholder.Id,
      WalletName = shareholder.FullName,
       Balance = 0,
         walletType = WalletType.ShareHolder
   };
   await _repositoryWrapper.Wallet.Add(wallet);
   return (_mapper.Map<ShareHolderDto>(shareholder),null);
    
    
      
}

public async Task<(List<ShareHolderDto> shareholders, int? totalCount, string? error)> GetAll(ShareHolderFilter filter)
    {
        var (shareholders, totalCount) = await _repositoryWrapper.ShareHolder.GetAll<ShareHolderDto>(s=>
            (filter.PhoneNumber == null || s.PhoneNumber == filter.PhoneNumber)&&
            (filter.FullName == null || s.FullName == filter.FullName),
            
            filter.PageNumber,filter.PageSize);
        return (shareholders,totalCount,null);
            
            
    }

public async Task<(ShareHolderDto? shareholder, string? error)> Update(Guid id ,ShareHolderUpdate shareholderUpdate,string language)
    {
        var shareholder = await _repositoryWrapper.ShareHolder.Get(x => x.Id == id);
        if (shareholder == null)
        {
            return (null,ErrorResponseException.GenerateLocalizedResponse("ShareholderNotFound","المساهم غير موجود",language));
        }
        _mapper.Map(shareholderUpdate,shareholder);
        await _repositoryWrapper.ShareHolder.Update(shareholder);
        var wallet = await _repositoryWrapper.Wallet.Get(x => x.WalletOwnerId == id);
        wallet.WalletName = shareholder.FullName;
        await _repositoryWrapper.Wallet.Update(wallet);
        return (_mapper.Map<ShareHolderDto>(shareholder),null);
      
    }

public async Task<(ShareHolderDto? shareholder, string? error)> Delete(Guid id,string language)
    {
        var shareholder = await _repositoryWrapper.ShareHolder.Get(x => x.Id == id);
        if (shareholder == null)
        {
            return (null,ErrorResponseException.GenerateLocalizedResponse("ShareholderNotFound","المساهم غير موجود",language));
        }
        await _repositoryWrapper.ShareHolder.SoftDelete(shareholder.Id);
        return (_mapper.Map<ShareHolderDto>(shareholder),null);
        
        
   
    }
public async Task<(ShareHolderDto? shareholder, string? error)> GetById(Guid id,string language)
    {
        var shareholder = await _repositoryWrapper.ShareHolder.Get(x => x.Id == id);
        if (shareholder == null)
        {
            return (null,ErrorResponseException.GenerateLocalizedResponse("ShareholderNotFound","المساهم غير موجود",language));
        }
        return (_mapper.Map<ShareHolderDto>(shareholder),null);
    }

}
