using AutoMapper;
using Deli.DATA;
using Deli.Entities;
using Deli.Interface;

namespace Deli.Repository
{

    public class WalletRepository : GenericRepository<Wallet , Guid> , IWalletRepository
    {
        public WalletRepository(DataContext context, IMapper mapper) : base(context, mapper)
        {
        }
    }
}
