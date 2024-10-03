using Deli.DATA.DTOs.Item;
using Deli.Entities;

namespace Deli.Interface
{
    public interface ITransactionRepository : IGenericRepository<Transaction , Guid>
    {
         public Task<PriceRangeDto> GetPriceRange();
    }
}
