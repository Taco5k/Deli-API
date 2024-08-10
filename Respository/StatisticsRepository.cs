using AutoMapper;
using Deli.DATA;
using Deli.Entities;
using Deli.Interface;

namespace Deli.Repository
{

    public class StatisticsRepository : GenericRepository<Statistics , Guid> , IStatisticsRepository
    {
        public StatisticsRepository(DataContext context, IMapper mapper) : base(context, mapper)
        {
        }
    }
}
