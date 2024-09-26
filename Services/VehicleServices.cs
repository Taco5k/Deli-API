using AutoMapper;
using Deli;
using Deli.DATA.DTOs;
using Deli.Entities;
using Deli.Interface;


namespace Jahiz.Services;

public interface IVehiclesService
{ 
    Task<(List<VehicleDto> dtos, int? totalCount, string? error)> GetAll(VehicleFilter filter, string? lang);
    Task<(VehicleDto? dto, string? error)> GetById(Guid id,string? lang);
    Task<(VehicleDto? dto, string? error)> Create(VehicleFormDto form, string? lang);
    Task<(VehicleDto? dto, string? error)> Update(Guid id , VehicleUpdateDto update, string? lang);
    Task<(VehicleDto? dto, string? error)> Delete(Guid id, string? lang);
}
public class VehiclesService : IVehiclesService
{
    private readonly IMapper _mapper;
    private readonly IRepositoryWrapper _repository;

    public VehiclesService(IMapper mapper, IRepositoryWrapper repository)
    {
        _mapper = mapper;
        _repository = repository;
    }

    public async Task<(List<VehicleDto> dtos, int? totalCount, string? error)> GetAll(VehicleFilter filter,string? lang)
    {
        var (dtos, totalCount) = await _repository.Vehicle.GetAll<VehicleDto>(
            e =>
                (
                    (filter.GovernorateId == null || e.GovernorateId == filter.GovernorateId )&&
                    
                    (filter.Number == null || e.Number.ToLower().Contains(filter.Number.ToLower())) &&
                   ( filter.Model == null || e.Model.ToLower().Contains(filter.Model.ToLower())) &&
                    (filter.Color == null || e.Color.ToLower().Contains(filter.Color.ToLower())) &&
                    (filter.ChassicNumber == null || e.ChassicNumber.ToLower().Contains(filter.ChassicNumber.ToLower()))&&
                    (filter.ShowNonOwnedVehiclesOnly == null || (e.UserId == null&&e.DeliveryGuyId == null))
                    ),
            filter.PageNumber, filter.PageSize);

        return (dtos, totalCount, null);
    }

    public async Task<(VehicleDto? dto, string? error)> GetById(Guid id,string? lang)
    {
        var dto = await _repository.Vehicle.Get<VehicleDto>(e => e.Id == id);
        if(dto == null)
            return (null, ErrorResponseException.GenerateLocalizedResponse("Vehicle Not Found", "المركبة غير موجودة ",lang));
        return (dto, null);
    }

    public async Task<(VehicleDto? dto, string? error)> Create(VehicleFormDto form,string? lang)
    {
        if (form.GovernorateId != null)
        {
            var gov = await _repository.Governorate.Get(e => e.Id == form.GovernorateId);
            if (gov == null)
                return (null, ErrorResponseException.GenerateLocalizedResponse("Governorate", "المحافظة",lang));
        }
    
        
        
        var vehicle = _mapper.Map<Vehicle>(form);
        await _repository.Vehicle.Add(vehicle);
        var dto = await _repository.Vehicle.Get<VehicleDto>(e => e.Id == vehicle.Id);
        return (dto, null);
    }

    public async Task<(VehicleDto? dto, string? error)> Update(Guid id, VehicleUpdateDto update,string? lang)
    {
        if (update.GovernorateId != null)
            await _repository.Governorate.Get(e => e.Id == update.GovernorateId);
        
        
        var vehicle = await _repository.Vehicle.Get(e => e.Id == id);
        if(vehicle == null)
            return (null, ErrorResponseException.GenerateLocalizedResponse("Vehicle", "المركبة",lang));
        _mapper.Map(update, vehicle);
        await _repository.Vehicle.Update(vehicle);
        var dto = await _repository.Vehicle.Get<VehicleDto>(e => e.Id == id);
        return (dto, null);
    }

    public async Task<(VehicleDto? dto, string? error)> Delete(Guid id,string? lang)
    {
        await _repository.Vehicle.SoftDelete(id);
        var deliveryguy = await _repository.DeliveryGuy.Get(e => e.VehicleId == id);
        if (deliveryguy != null)
        {
            deliveryguy.VehicleId = null;
            await _repository.DeliveryGuy.Update(deliveryguy);
        }
        var deliveryUser = await _repository.User.Get(e => e.VehicleId == id);
        if (deliveryUser != null)
        {
            deliveryUser.VehicleId = null;
            await _repository.User.Update(deliveryUser);
        }
        var dto = await _repository.Vehicle.Get<VehicleDto>(e => e.Id == id);
        return (dto, null);
    }
}