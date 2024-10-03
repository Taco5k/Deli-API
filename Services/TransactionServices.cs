
using AutoMapper;
using Deli.Repository;
using Deli.Services;
using Deli.DATA.DTOs;
using Deli.DATA.DTOs.Item;
using Deli.Entities;
using Deli.Interface;

namespace Deli.Services;


public interface ITransactionServices
{
    Task<(TransactionDto? transaction, string? error)> Create(TransactionForm transactionForm, string? language);
    Task<(List<TransactionDto> transactions, int? totalCount, string? error,decimal totalAmount)> GetAll(TransactionFilter filter);
Task<(TransactionDto? transaction, string? error)> GetById(Guid id,string? language);
Task<PriceRangeDto> GetPriceRange();
}

public class TransactionServices : ITransactionServices
{
    private readonly IMapper _mapper;
    private readonly IRepositoryWrapper _repositoryWrapper;

    public TransactionServices(
        IMapper mapper,
        IRepositoryWrapper repositoryWrapper
    )
    {
        _mapper = mapper;
        _repositoryWrapper = repositoryWrapper;
    }


    public async Task<(TransactionDto? transaction, string? error)> Create(TransactionForm transactionForm,
        string? language)
    {
        if (transactionForm.FromWalletId != null)
        {
            var walletFrom = await _repositoryWrapper.Wallet.Get(t => t.Id == transactionForm.FromWalletId);
            var walletTo = await _repositoryWrapper.Wallet.Get(t => t.Id == transactionForm.ToWalletId);
            if (walletFrom == null || walletTo == null)
            {
                return (null,
                    ErrorResponseException.GenerateLocalizedResponse("WalletNotFound", "لمحفظة غير موجودة", language));
            }

            var transaction = _mapper.Map<Transaction>(transactionForm);
            walletFrom.Balance -= transactionForm.Amount;
            walletTo.Balance += transactionForm.Amount;
            var resault = await _repositoryWrapper.Transaction.Add(transaction);
            await _repositoryWrapper.Wallet.Update(walletFrom);
            await _repositoryWrapper.Wallet.Update(walletTo);
            return (_mapper.Map<TransactionDto>(resault), null);
        }
        else
        {
            var walletTo = await _repositoryWrapper.Wallet.Get(t => t.Id == transactionForm.ToWalletId);
            if (walletTo == null)
            {
                return (null,
                    ErrorResponseException.GenerateLocalizedResponse("WalletNotFound", "لمحفظة غير موجودة", language));
            }
            var transaction = _mapper.Map<Transaction>(transactionForm);
            walletTo.Balance += transactionForm.Amount;
            var resault = await _repositoryWrapper.Transaction.Add(transaction);
            await _repositoryWrapper.Wallet.Update(walletTo);
            return (_mapper.Map<TransactionDto>(resault), null);
        }


    }

    public async Task<(List<TransactionDto> transactions, int? totalCount, string? error,decimal totalAmount)> GetAll(
        TransactionFilter filter)
    {
        if (filter.InventoryId != null)
        {
            var wallet = await _repositoryWrapper.Wallet.Get(t => t.WalletOwnerId == filter.InventoryId);
            if(wallet != null)
            filter.WalletId = wallet.Id;
            
        }
        var transactions = await _repositoryWrapper.Transaction.GetAll<TransactionDto>(t =>
                (filter.WalletId == null || t.FromWalletId == filter.WalletId || t.ToWalletId == filter.WalletId) &&
                (filter.StartDate == null || t.CreationDate >= filter.StartDate) &&
                (filter.EndDate == null || t.CreationDate <= filter.EndDate) &&
                (filter.MaxAmount == null || t.Amount <= filter.MaxAmount) &&
                
                (filter.MinAmount == null || t.Amount >= filter.MinAmount)&&
                (filter.TransactionType == null || t.TransactionType == filter.TransactionType)

            , filter.PageNumber, filter.PageSize);
        decimal totalAmount = 0;
        if (filter.WalletId != null)
        {
            var totalAmountSpent =transactions.data.Where
                    (t => t.FromWalletId == filter.WalletId).Sum(t => t.Amount);
                var totalAmountReceived = transactions.data.Where
                    (t => t.ToWalletId == filter.WalletId).Sum(t => t.Amount);
                     totalAmount = totalAmountReceived - totalAmountSpent;
        }
        return (transactions.data, transactions.totalCount,null,totalAmount);

    }



    public async Task<(TransactionDto? transaction, string? error)> GetById(Guid id, string? language)
    {
        var transaction = await _repositoryWrapper.Transaction.Get<TransactionDto>(t => t.Id == id);
        if (transaction == null)
        {
            return (null,
                ErrorResponseException.GenerateLocalizedResponse("TransactionNotFound", "العملية غير موجودة",
                    language));
        }

        return (transaction, null);

    }
    public async Task<PriceRangeDto> GetPriceRange()
    {
        return await _repositoryWrapper.Transaction.GetPriceRange();
    }
   
}
