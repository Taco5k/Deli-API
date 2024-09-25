using AutoMapper;
using Deli.DATA;
using Deli.DATA.DTOs.Item;
using Deli.Entities;
using Deli.Interface;
using Microsoft.EntityFrameworkCore;

namespace Deli.Repository
{

    public class TransactionRepository : GenericRepository<Transaction , Guid> , ITransactionRepository
    {
        public TransactionRepository(DataContext context, IMapper mapper) : base(context, mapper)
        {
            
        }
        public async Task<PriceRangeDto> GetPriceRange()
        {
            var min = await _dbContext.Transactions.MinAsync(t => t.Amount);
            var max = await _dbContext.Transactions.MaxAsync(t => t.Amount);
            return (new PriceRangeDto
            {
                LowestPrice = (double)min,
               HighestPrice = (double)max
            });
        }
    }
}
