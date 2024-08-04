using AutoMapper;
using Deli.DATA;
using Deli.Entities;
using Deli.Interface;

namespace Deli.Repository
{

    public class TransferRepository : GenericRepository<Transfer , Guid> , ITransferRepository
    {
        public TransferRepository(DataContext context, IMapper mapper) : base(context, mapper)
        {
        }
    }
}
