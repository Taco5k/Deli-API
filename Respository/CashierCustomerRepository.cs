using AutoMapper;
using Deli.DATA;
using Deli.Entities;
using Deli.Interface;

namespace Deli.Repository
{

    public class CashierCustomerRepository : GenericRepository<CashierCustomer , Guid> , ICashierCustomerRepository
    {
        public CashierCustomerRepository(DataContext context, IMapper mapper) : base(context, mapper)
        {
        }
    }
}
