
using AutoMapper;
using Deli.Repository;
using Deli.Services;
using Deli.DATA.DTOs;
using Deli.Entities;
using Deli.Interface;

namespace Deli.Services;


public interface IRolePermissionServices
{
Task<(RolePermission? rolepermission, string? error)> Create(RolePermissionForm rolepermissionForm );
Task<(List<RolePermissionDto> rolepermissions, int? totalCount, string? error)> GetAll(RolePermissionFilter filter);
Task<(RolePermission? rolepermission, string? error)> Update(Guid id , RolePermissionUpdate rolepermissionUpdate);
Task<(RolePermission? rolepermission, string? error)> Delete(Guid id);
}

public class RolePermissionServices : IRolePermissionServices
{
private readonly IMapper _mapper;
private readonly  IRepositoryWrapper _repositoryWrapper;

public RolePermissionServices(
    IMapper mapper ,
    IRepositoryWrapper repositoryWrapper
    )
{
    _mapper = mapper;
    _repositoryWrapper = repositoryWrapper;
}
   
   
public async Task<(RolePermission? rolepermission, string? error)> Create(RolePermissionForm rolepermissionForm )
{
    throw new NotImplementedException();
      
}

public async Task<(List<RolePermissionDto> rolepermissions, int? totalCount, string? error)> GetAll(RolePermissionFilter filter)
    {
        throw new NotImplementedException();
    }

public async Task<(RolePermission? rolepermission, string? error)> Update(Guid id ,RolePermissionUpdate rolepermissionUpdate)
    {
        throw new NotImplementedException();
      
    }

public async Task<(RolePermission? rolepermission, string? error)> Delete(Guid id)
    {
        throw new NotImplementedException();
   
    }

}
