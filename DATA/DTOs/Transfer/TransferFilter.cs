using Deli.Entities;

namespace Deli.DATA.DTOs
{

    public class TransferFilter : BaseFilter 
    {
        public TransferStatus? Status { get; set; }
       public Priority? Priority { get; set; }
       public Guid? DeliveryGuyId { get; set; }
        public Guid? ToInventoryId { get; set; }
        public Guid? FromInventoryId { get; set; }
        public Guid? UserId { get; set; }
        public Guid? InventoryId { get; set; }
       
    }
}
