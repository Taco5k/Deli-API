using AutoMapper;
using Deli.DATA;
using Deli.Entities;
using Deli.Interface;

namespace Deli.Repository
{

    public class DeliveryOrderRepository : GenericRepository<DeliveryOrder , Guid> , IDeliveryOrderRepository
    {
        public DeliveryOrderRepository(DataContext context, IMapper mapper) : base(context, mapper)
        {
        }
    }
}
