using AutoMapper;
using Deli.DATA;
using Deli.Entities;
using Deli.Interface;

namespace Deli.Repository
{

    public class QuestionsRepository : GenericRepository<Questions , Guid> , IQuestionsRepository
    {
        public QuestionsRepository(DataContext context, IMapper mapper) : base(context, mapper)
        {
        }
    }
}
