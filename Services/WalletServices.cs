
using AutoMapper;
using Deli.Repository;
using Deli.Services;
using Deli.DATA.DTOs;
using Deli.Entities;
using Deli.Interface;

namespace Deli.Services;


public interface IWalletServices
{
Task<(WalletDto? wallet, string? error)> Create(WalletForm walletForm,string language);
Task<(List<WalletDto> wallets, int? totalCount, string? error)> GetAll(WalletFilter filter,string language);
//Task<(WalletDto? wallet, string? error)> Update(Guid id , WalletUpdate walletUpdate,string language);
Task<(WalletDto? wallet, string? error)> Delete(Guid id,string language);
Task<WalletDto?> GetById(Guid id,string language);
Task<(WalletDto? wallet, string? error)> GetMyWallet(Guid ownerId,string language);
}

public class WalletServices : IWalletServices
{
    private readonly IMapper _mapper;
    private readonly IRepositoryWrapper _repositoryWrapper;

    public WalletServices(
        IMapper mapper,
        IRepositoryWrapper repositoryWrapper
    )
    {
        _mapper = mapper;
        _repositoryWrapper = repositoryWrapper;
    }


    public async Task<(WalletDto? wallet, string? error)> Create(WalletForm walletForm, string language)
    {
        if(walletForm.WalletName == null && walletForm.WalletOwnerId == null)
        {
            return (null, ErrorResponseException.GenerateLocalizedResponse("Wallet Name or Owner Id is required","اسم المحفظة او رقم المستخدم مطلوب", language));
        }
        var wallet = _mapper.Map<Wallet>(walletForm);
        if (walletForm.WalletOwnerId != null)
        {
            var (owner,type) = await GetOwner(walletForm.WalletOwnerId.Value);
            if (owner == null)
            {
                return (null,
                    ErrorResponseException.GenerateLocalizedResponse("Wallet Owner Not Found", "صاحب المحفظة غير موجود", language));
            }
            if(walletForm.WalletName == null)
            {
                wallet.WalletName = owner.FullName;
                wallet.walletType = type;
            }
        }
        else
        {
            wallet.walletType = WalletType.Custom;
        }

        var result = await _repositoryWrapper.Wallet.Add(wallet);
        if (result == null)
        {
            return (null, ErrorResponseException.GenerateLocalizedResponse("Failed to create wallet","فشل في انشاء المحفظة", language));
        }
        return (_mapper.Map<WalletDto>(result), null);
    }

    public async Task<(List<WalletDto> wallets, int? totalCount, string? error)> GetAll(WalletFilter filter,
        string language)
    {
        var wallets = await _repositoryWrapper.Wallet.GetAll<WalletDto>(w=>
            (filter.MinBalance == null || w.Balance >= filter.MinBalance)&&
            (filter.MaxBalance == null || w.Balance <= filter.MaxBalance)&&
            (filter.walletType == null || w.walletType == filter.walletType)
            
            ,filter.PageNumber,filter.PageSize);
        return (wallets.data, wallets.totalCount, null);
        
    }
    public async Task<WalletDto?> GetById(Guid id, string language)
    {
        var wallet = await _repositoryWrapper.Wallet.Get(w => w.Id == id);
        if (wallet == null)
        {
            return null;
        }
        return _mapper.Map<WalletDto>(wallet);
    }


    public async Task<(WalletDto? wallet, string? error)> Delete(Guid id, string language)
    {
        var wallet = await _repositoryWrapper.Wallet.Get(w => w.Id == id);
        if (wallet == null)
        {
            return (null, ErrorResponseException.GenerateLocalizedResponse("Wallet Not Found","المحفظة غير موجودة", language));
        }
        var result = await _repositoryWrapper.Wallet.SoftDelete(wallet.Id);
        if (result == null)
        {
            return (null, ErrorResponseException.GenerateLocalizedResponse("Failed to delete wallet","فشل في حذف المحفظة", language));
        }
        return (_mapper.Map<WalletDto>(wallet), null);

    }
    public async Task<(WalletDto? wallet, string? error)> GetMyWallet(Guid ownerId, string language)
    {
        var wallet = await _repositoryWrapper.Wallet.Get(w => w.WalletOwnerId == ownerId);
        if (wallet == null)
        {
            return (null, ErrorResponseException.GenerateLocalizedResponse("Wallet Not Found","المحفظة غير موجودة", language));
        }
        return (_mapper.Map<WalletDto>(wallet), null);
    }

    private async Task<(WalletOwner? owner,WalletType? type)> GetOwner(Guid ownerId)
    {
        var owner = await _repositoryWrapper.User.Get(u => u.Id == ownerId);
        if (owner != null)
        {
            return (owner,WalletType.Delivery); 
        }

       
        var ownerInventory = await _repositoryWrapper.Inventory.Get(i => i.Id == ownerId);
        if (ownerInventory != null)
        {
            return (ownerInventory,WalletType.Inventory); 
        }

    
        // var ownerShareholder = await _repositoryWrapper.Shareholder.Get(s => s.Id == ownerId);
        // if (ownerShareholder != null)
        // {
        //     return ownerShareholder; 
        // }

      
        return (null,null);
    }
}
