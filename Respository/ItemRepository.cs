using System.Linq.Expressions;
using AutoMapper;
using Deli.DATA;
using Deli.DATA.DTOs.Item;
using Deli.Entities;
using Deli.Interface;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query;

namespace Deli.Repository
{

    public class ItemRepository : GenericRepository<Item , Guid> , IItemRepository
    {
        public ItemRepository(DataContext context, IMapper mapper) : base(context, mapper)
        {
          
        }
        public async Task<IQueryable<Item>> GetAllQueryable(Expression<Func<Item, bool>>? predicate)
        {
            var query = predicate == null
                ? _dbContext.Items.AsNoTracking()
                : _dbContext.Items.AsNoTracking()
                    .Where(predicate);
            query = query.OrderBy(_ => Guid.NewGuid());
            return (query);
        }
        public (List<ItemDto> data, int totalCount) ExecuteItemDtoQuery(IQueryable<ItemDto> query, int pageNumber, int pageSize)
        {
            var totalCount = query.Count();
            var data = pageNumber == 0
                ? query.ToList()
                : query.Skip(pageSize * (pageNumber - 1)).Take(pageSize).ToList();

            return (data, totalCount);
        }
        public async Task<float> AvgRating(Guid id) =>
            await _dbContext.Reviews
                .Where(e => e.ItemId == id)
                .Select(e => (float?)e.Rating)
                .AverageAsync() ?? 0f;
        
        public async Task<int> ReviewsCount(Guid id) =>
            await _dbContext.Reviews
                .CountAsync(e => e.ItemId == id && !e.Deleted);
        
    }
}