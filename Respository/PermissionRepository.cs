using AutoMapper;
using Deli.DATA;
using Deli.Entities;
using Deli.Interface;

namespace Deli.Repository
{

    public class PermissionRepository : GenericRepository<Permission , Guid> , IPermissionRepository
    {
        public PermissionRepository(DataContext context, IMapper mapper) : base(context, mapper)
        {
        }
    }
}
