using AutoMapper;
using Deli.DATA;
using Deli.Entities;
using Deli.Interface;

namespace Deli.Repository
{

    public class TransactionRepository : GenericRepository<Transaction , Guid> , ITransactionRepository
    {
        public TransactionRepository(DataContext context, IMapper mapper) : base(context, mapper)
        {
        }
    }
}
