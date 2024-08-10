
using AutoMapper;
using Deli.Entities;
using Deli.Repository;
using Deli.Services;
using Deli.DATA.DTOs;
using Deli.Interface;

namespace Deli.Services;


public interface IPartnersServices
{
Task<(Partners? partners, string? error)> Create(PartnersForm partnersForm,string Language);
Task<(List<PartnersDto> partnerss, int? totalCount, string? error)> GetAll(PartnersFilter filter);
Task<(Partners? partners, string? error)> Update(Guid id , PartnersUpdate partnersUpdate,string Language);
Task<(Partners? partners, string? error)> Delete(Guid id,string Language);
Task<(PartnersDto? partners, string? error)> GetById(Guid id,string Language);
}

public class PartnersServices : IPartnersServices
{
private readonly IMapper _mapper;
private readonly IRepositoryWrapper _repositoryWrapper;

public PartnersServices(
    IMapper mapper ,
    IRepositoryWrapper repositoryWrapper
    )
{
    _mapper = mapper;
    _repositoryWrapper = repositoryWrapper;
}
   
   
public async Task<(Partners? partners, string? error)> Create(PartnersForm partnersForm,string Language)
{
   var partner = _mapper.Map<Partners>(partnersForm);
   var result = await _repositoryWrapper.Partners.Add(partner);
   if(result == null)
   {
       return (null, ErrorResponseException.GenerateLocalizedResponse("Error in creating partner","خطا في انشاء الشريك",Language));
   }
    return (partner, null);
}

public async Task<(List<PartnersDto> partnerss, int? totalCount, string? error)> GetAll(PartnersFilter filter)
    {
        var (result,TotalCount) = await _repositoryWrapper.Partners.GetAll<PartnersDto>(p=>
            filter.Name == null || p.Name.Contains(filter.Name),
            
            filter.PageNumber,filter.PageSize);
        return (result, TotalCount, null);
    }

public async Task<(Partners? partners, string? error)> Update(Guid id ,PartnersUpdate partnersUpdate,string Language)
    {
        var partner = await _repositoryWrapper.Partners.GetById(id);
        if(partner == null)
        {
            return (null, ErrorResponseException.GenerateLocalizedResponse("Partner not found","الشريك غير موجود",Language));
        }
        _mapper.Map(partnersUpdate, partner);
        var result = await _repositoryWrapper.Partners.Update(partner);
        if(result == null)
        {
            return (null, ErrorResponseException.GenerateLocalizedResponse("Error in updating partner","خطا في تحديث الشريك",Language));
        }
        return (partner, null);
        
      
    }

public async Task<(Partners? partners, string? error)> Delete(Guid id,string Language)
    {
       var partner = await _repositoryWrapper.Partners.GetById(id);
         if(partner == null)
         {
              return (null, ErrorResponseException.GenerateLocalizedResponse("Partner not found","الشريك غير موجود",Language));
         }
         var result = await _repositoryWrapper.Partners.SoftDelete(id);
         return (result, null);
       
   
    }
public async Task<(PartnersDto? partners, string? error)> GetById(Guid id,string Language)
    {
        var partner = await _repositoryWrapper.Partners.GetById(id);
        if(partner == null)
        {
            return (null, ErrorResponseException.GenerateLocalizedResponse("Partner not found","الشريك غير موجود",Language));
        }
        var result = _mapper.Map<PartnersDto>(partner);
        return (result, null);
    }

}
