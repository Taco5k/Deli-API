using AutoMapper;
using Deli.DATA;
using Deli.Entities;
using Deli.Interface;

namespace Deli.Repository
{

    public class ShareHolderRepository : GenericRepository<ShareHolder , Guid> , IShareHolderRepository
    {
        public ShareHolderRepository(DataContext context, IMapper mapper) : base(context, mapper)
        {
        }
    }
}
