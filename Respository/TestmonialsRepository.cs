using AutoMapper;
using Deli.DATA;
using Deli.Entities;
using Deli.Interface;

namespace Deli.Repository
{

    public class TestmonialsRepository : GenericRepository<Testmonials , Guid> , ITestmonialsRepository
    {
        public TestmonialsRepository(DataContext context, IMapper mapper) : base(context, mapper)
        {
        }
    }
}
