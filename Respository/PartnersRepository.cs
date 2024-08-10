using AutoMapper;
using Deli.DATA;
using Deli.Entities;
using Deli.Interface;

namespace Deli.Repository
{

    public class PartnersRepository : GenericRepository<Partners , Guid> , IPartnersRepository
    {
        public PartnersRepository(DataContext context, IMapper mapper) : base(context, mapper)
        {
        }
    }
}
