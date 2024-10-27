using AutoMapper;
using Deli.DATA;
using Deli.Entities;
using Deli.Interface;
using Microsoft.EntityFrameworkCore;

namespace Deli.Repository
{

    public class OrderRepository : GenericRepository<Order , Guid> , IOrderRepository
    {
        public OrderRepository(DataContext context, IMapper mapper) : base(context, mapper)
        {
        }
        public async Task<Order> GetLastOrder(Guid userId) =>
            await _dbContext.Orders
                .Include(e=>e.OrderItem)
                .Where(e => e.UserId == userId)
                .OrderByDescending(e => e.CreationDate)
                .FirstOrDefaultAsync();
    }
}
