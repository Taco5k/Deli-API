using Deli.Controllers;
using Deli.DATA.DTOs;
using Deli.Services;
using Jahiz.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Jahiz.Controllers;


public class VehiclesController : BaseController
{
    private readonly IVehiclesService _vehiclesService;

    public VehiclesController(IVehiclesService vehiclesService)
    {
        _vehiclesService = vehiclesService;
    }

    [Authorize]
    [HttpGet]
    public async Task<ActionResult<List<VehicleDto>>> GetAll([FromQuery] VehicleFilter filter) => 
        Ok(await _vehiclesService.GetAll(filter,Language), filter.PageNumber, filter.PageSize);
 
    [Authorize]
    [HttpPost]
    public async Task<ActionResult<VehicleDto>> Create([FromBody] VehicleFormDto form) => 
        Ok(await _vehiclesService.Create(form,Language));
 
    [Authorize]
    [HttpPut("{id}")]
    public async Task<ActionResult<VehicleDto>> Update([FromBody] VehicleUpdateDto update, Guid id) => 
        Ok(await _vehiclesService.Update(id, update,Language));
 
    [Authorize]
    [HttpDelete("{id}")]
    public async Task<ActionResult<VehicleDto>> Delete(Guid id) => 
        Ok(await _vehiclesService.Delete(id,Language));
}   