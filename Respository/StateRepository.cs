using AutoMapper;
using Deli.DATA;
using Deli.Entities;
using Deli.Interface;

namespace Deli.Repository
{

    public class StateRepository : GenericRepository<State , Guid> , IStateRepository
    {
        public StateRepository(DataContext context, IMapper mapper) : base(context, mapper)
        {
        }
    }
}
