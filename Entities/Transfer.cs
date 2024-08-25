using System.ComponentModel.DataAnnotations.Schema;
using Deli.DATA.DTOs;
using OneSignalApi.Model;

namespace Deli.Entities
{
    public class Transfer : BaseEntity<Guid>
    {   
       
     
       public Priority Priority { get; set; }
        public string? Note { get; set; }
        public Guid? ToInventoryId { get; set; }
        public Inventory? ToInventory { get; set; }
        public Guid? FromInventoryId { get; set; }
        public Inventory? FromInventory { get; set; }
        public Guid? UserId { get; set; }
        public AppUser? User { get; set; }
        public TransferStatus Status { get; set; }
        public DateTime? DateOfApproval { get; set; }
        public DateTime? DateOfDelivering { get; set; }
        public DateTime? DateOfCompletion { get; set; }
        public DateTime? DateOfRejection { get; set; }
        public DateTime? DateOfCancellation { get; set; } 
        public List<ItemTransfer>? ItemOrders { get; set; }
        public Guid? DeliveryGuyId { get; set; }
        public DeliveryGuy? DeliveryGuy { get; set; }
        public Guid? OrderId { get; set; }
        public Order? Order { get; set; }
        

    }
    public enum Priority
    {
        Low,
        Medium,
        High
    }
    public enum TransferStatus
    {
        Pending=1,
        Approved=2,
        Delivering=3,
        Completed=4,
        Rejected=5,
        Cancelled=6
      
    }
}
