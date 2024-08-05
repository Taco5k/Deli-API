using AutoMapper;
using Deli.DATA;
using Deli.Entities;
using Deli.Interface;

namespace Deli.Repository
{

    public class DeliveryGuyRepository : GenericRepository<DeliveryGuy , Guid> , IDeliveryGuyRepository
    {
        public DeliveryGuyRepository(DataContext context, IMapper mapper) : base(context, mapper)
        {
        }
    }
}
