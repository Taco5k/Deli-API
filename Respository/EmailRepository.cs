using AutoMapper;
using Deli.DATA;
using Deli.Entities;
using Deli.Interface;

namespace Deli.Repository
{

    public class EmailRepository : GenericRepository<Email , Guid> , IEmailRepository
    {
        public EmailRepository(DataContext context, IMapper mapper) : base(context, mapper)
        {
        }
    }
}
