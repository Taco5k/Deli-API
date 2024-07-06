using AutoMapper;
using Deli.DATA;
using Deli.Entities;
using Deli.Interface;

namespace Deli.Repository
{

    public class InventoryItemRepository : GenericRepository<InventoryItem , Guid> , IInventoryItemRepository
    {
        public InventoryItemRepository(DataContext context, IMapper mapper) : base(context, mapper)
        {
        }
    }
}
