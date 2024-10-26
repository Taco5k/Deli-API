using Deli.Entities;

namespace Deli.Interface
{
    public interface IOrderRepository : IGenericRepository<Order , Guid>
    {
         Task<Order> GetLastOrder(Guid userId);
    }
}
