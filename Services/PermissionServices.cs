//
// using AutoMapper;
// using Deli.Repository;
// using Deli.Services;
// using Deli.DATA.DTOs;
// using Deli.DATA.DTOs.roles;
// using Deli.Entities;
// using Deli.Interface;
//
// namespace Deli.Services;
//
//
// public interface IPermissionServices
// {
// Task<(Permission? permission, string? error)> Create(PermissionForm permissionForm );
// Task<(List<PermissionDto> permissions, int? totalCount, string? error)> GetAll(PermissionFilter filter);
// Task<(Permission? permission, string? error)> Update(Guid id , PermissionUpdate permissionUpdate);
// Task<(Permission? permission, string? error)> Delete(Guid id);
// }
//
// public class PermissionServices : IPermissionServices
// {
// private readonly IMapper _mapper;
// private readonly IRepositoryWrapper _repositoryWrapper;
//
// public PermissionServices(
//     IMapper mapper ,
//     IRepositoryWrapper repositoryWrapper
//     )
// {
//     _mapper = mapper;
//     _repositoryWrapper = repositoryWrapper;
// }
//    
//    
// public async Task<(Permission? permission, string? error)> Create(PermissionForm permissionForm )
// {
//     throw new NotImplementedException();
//       
// }
//
// public async Task<(List<PermissionDto> permissions, int? totalCount, string? error)> GetAll(PermissionFilter filter)
//     {
//         throw new NotImplementedException();
//     }
//
// public async Task<(Permission? permission, string? error)> Update(Guid id ,PermissionUpdate permissionUpdate)
//     {
//         throw new NotImplementedException();
//       
//     }
//
// public async Task<(Permission? permission, string? error)> Delete(Guid id)
//     {
//         throw new NotImplementedException();
//    
//     }
//
// }
