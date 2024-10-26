using System.Linq.Expressions;
using Deli.DATA.DTOs.Item;
using Deli.Entities;
using Microsoft.EntityFrameworkCore.Query;

namespace Deli.Interface
{
    public interface IItemRepository : IGenericRepository<Item , Guid>
    {
        public (List<ItemDto> data, int totalCount) ExecuteItemDtoQuery(IQueryable<ItemDto> query, int pageNumber,
            int pageSize);
        Task<float> AvgRating(Guid id);
        Task<int> ReviewsCount(Guid id);
        Task<IQueryable<Item>> GetAllQueryable(Expression<Func<Item, bool>>? predicate);
    }
}