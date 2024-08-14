
using AutoMapper;
using Deli.Repository;
using Deli.Services;
using Deli.DATA.DTOs;
using Deli.Entities;
using Deli.Interface;

namespace Deli.Services;


public interface IStateServices
{
Task<(StateDto? state, string? error)> Create(StateForm stateForm ,string lang);
Task<(List<StateDto> states, int? totalCount, string? error)> GetAll(StateFilter filter,string lang);
Task<(State? state, string? error)> Update(Guid id , StateUpdate stateUpdate,string lang);
Task<(State? state, string? error)> Delete(Guid id,string lang);
}

public class StateServices : IStateServices
{
private readonly IMapper _mapper;
private readonly IRepositoryWrapper _repositoryWrapper;

public StateServices(
    IMapper mapper ,
    IRepositoryWrapper repositoryWrapper
    )
{
    _mapper = mapper;
    _repositoryWrapper = repositoryWrapper;
}
   
   
public async Task<(StateDto? state, string? error)> Create(StateForm stateForm ,string lang)
{
    if(stateForm.GovernorateId==null)
    {
        return (null, ErrorResponseException.GenerateLocalizedResponse("Gov not found","لم يتم العثور على المحافظة",lang));
    }
   var state = _mapper.Map<State>(stateForm);
   var result = await _repositoryWrapper.State.Add(state);
   var resaultDto = _mapper.Map<StateDto>(result);
   return (resaultDto, null);
   
   
      
}

public async Task<(List<StateDto> states, int? totalCount, string? error)> GetAll(StateFilter filter, string lang)
    {
        var (states, totalCount) = await _repositoryWrapper.State.GetAll<StateDto>(s=>
            filter.GovernorateId == null || s.governorateId == filter.GovernorateId,
            
            filter.PageNumber, filter.PageSize);
        foreach (var state in states)
        {
           var originalState = await _repositoryWrapper.State.Get(s=>s.Id==state.Id);
            state.Name=ErrorResponseException.GenerateLocalizedResponse(originalState.Name,originalState.ArName,lang);
        }
        return (states, totalCount, null);
    }

public async Task<(State? state, string? error)> Update(Guid id ,StateUpdate stateUpdate,string lang)
    {
       var state = await _repositoryWrapper.State.Get(s=>s.Id==id);
     var governorate = await _repositoryWrapper.Governorate.Get(g=>g.Id==stateUpdate.GovernorateId);
     if(governorate==null)
     {
         return (null, ErrorResponseException.GenerateLocalizedResponse("Gov not found","لم يتم العثور على المحافظة",lang));
     }
     _mapper.Map(stateUpdate,state);
     var result = await _repositoryWrapper.State.Update(state);
     return (result, null);
      
    }

public async Task<(State? state, string? error)> Delete(Guid id,string lang)
    {
       var state = await _repositoryWrapper.State.Get(s=>s.Id==id);
       if(state==null)
       {
           return (null, ErrorResponseException.GenerateLocalizedResponse("State not found","لم يتم العثور على المحافظة",lang));
       }
       var result = await _repositoryWrapper.State.SoftDelete(id);
       return (result, null);
   
    }

}
