using AutoMapper;
using Deli.DATA;
using Deli.Entities;
using Deli.Interface;

namespace Deli.Repository
{

    public class VehicleRepository : GenericRepository<Vehicle , Guid> , IVehicleRepository
    {
        public VehicleRepository(DataContext context, IMapper mapper) : base(context, mapper)
        {
        }
    }
}
