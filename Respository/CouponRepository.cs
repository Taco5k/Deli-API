using AutoMapper;
using Deli.DATA;
using Deli.Entities;
using Deli.Interface;

namespace Deli.Repository
{

    public class CouponRepository : GenericRepository<Coupon , Guid> , ICouponRepository
    {
        public CouponRepository(DataContext context, IMapper mapper) : base(context, mapper)
        {
        }
    }
}
