using AutoMapper;
using Deli.DATA;
using Deli.Entities;
using Deli.Interface;

namespace Deli.Repository
{

    public class RoleRepository : GenericRepository<Role , Guid> , IRoleRepository
    {
        public RoleRepository(DataContext context, IMapper mapper) : base(context, mapper)
        {
        }
    }
}
