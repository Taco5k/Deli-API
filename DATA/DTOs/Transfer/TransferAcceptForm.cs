using Deli.Entities;

namespace Deli.DATA.DTOs
{

    public class TransferAcceptForm
    {
        public List<OrderItemForm>? ItemOrders { get; set; }
        public Guid? FromInventoryId { get; set; }
        
    }
}
