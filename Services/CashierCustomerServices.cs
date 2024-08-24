
using AutoMapper;
using Deli.Repository;
using Deli.Services;
using Deli.DATA.DTOs;
using Deli.Entities;
using Deli.Interface;

namespace Deli.Services;


public interface ICashierCustomerServices
{
Task<(CashierCustomer? cashiercustomer, string? error)> Create(CashierCustomerForm cashiercustomerForm );
Task<(List<CashierCustomerDto> cashiercustomers, int? totalCount, string? error)> GetAll(CashierCustomerFilter filter);
Task<(CashierCustomer? cashiercustomer, string? error)> Update(Guid id , CashierCustomerUpdate cashiercustomerUpdate, string? language);
Task<(CashierCustomer? cashiercustomer, string? error)> Delete(Guid id, string? language);
Task<(CashierCustomerDto? cashiercustomer, string? error)> Get(Guid id, string? language);
}

public class CashierCustomerServices : ICashierCustomerServices
{
    private readonly IMapper _mapper;
    private readonly IRepositoryWrapper _repositoryWrapper;

    public CashierCustomerServices(
        IMapper mapper,
        IRepositoryWrapper repositoryWrapper
    )
    {
        _mapper = mapper;
        _repositoryWrapper = repositoryWrapper;
    }


    public async Task<(CashierCustomer? cashiercustomer, string? error)> Create(CashierCustomerForm cashiercustomerForm)
    {
        var cashiercustomer = _mapper.Map<CashierCustomer>(cashiercustomerForm);
        var result = await _repositoryWrapper.CashierCustomer.Add(cashiercustomer);
        return (result, null);

    }

    public async Task<(List<CashierCustomerDto> cashiercustomers, int? totalCount, string? error)> GetAll(
        CashierCustomerFilter filter)
    {
        var result = await _repositoryWrapper.CashierCustomer.GetAll<CashierCustomerDto>(c
                => (filter.FullName == null || c.FullName.Contains(filter.FullName))
            , filter.PageNumber, filter.PageSize);
        return (result.data, result.totalCount, null);
    }

    public async Task<(CashierCustomer? cashiercustomer, string? error)> Update(Guid id,
        CashierCustomerUpdate cashiercustomerUpdate, string? language)
    {
        var cashiercustomer = await _repositoryWrapper.CashierCustomer.Get(c => c.Id == id);
        if (cashiercustomer == null)
            return (null,
                ErrorResponseException.GenerateLocalizedResponse("CashierCustomerNotFound", "لم يتم العثور على العميل",
                    language));

        _mapper.Map(cashiercustomerUpdate, cashiercustomer);
        var result = await _repositoryWrapper.CashierCustomer.Update(cashiercustomer);
        return (result, null);
    }


    public async Task<(CashierCustomer? cashiercustomer, string? error)> Delete(Guid id, string? language)
    {
        var cashiercustomer = await _repositoryWrapper.CashierCustomer.Get(c => c.Id == id);
        if (cashiercustomer == null)
            return (null,
                ErrorResponseException.GenerateLocalizedResponse("CashierCustomerNotFound", "لم يتم العثور على العميل",
                    language));

        var result = await _repositoryWrapper.CashierCustomer.Delete(cashiercustomer.Id);
        return (result, null);
    }

    public async Task<(CashierCustomerDto? cashiercustomer, string? error)> Get(Guid id, string? language)
    {
        var cashiercustomer = await _repositoryWrapper.CashierCustomer.Get<CashierCustomerDto>(c => c.Id == id);
        if (cashiercustomer == null)
            return (null,
                ErrorResponseException.GenerateLocalizedResponse("CashierCustomerNotFound", "لم يتم العثور على العميل",
                    language));

        return (cashiercustomer, null);
    }
}

