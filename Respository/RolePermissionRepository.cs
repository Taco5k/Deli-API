using AutoMapper;
using Deli.DATA;
using Deli.Entities;
using Deli.Interface;

namespace Deli.Repository
{

    public class RolePermissionRepository : GenericRepository<RolePermission , Guid> , IRolePermissionRepository
    {
        public RolePermissionRepository(DataContext context, IMapper mapper) : base(context, mapper)
        {
        }
    }
}
