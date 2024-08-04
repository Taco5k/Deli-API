namespace Deli.Entities;

public class ItemTransfer : BaseEntity<Guid>
{
    public Guid? ItemId { get; set; }
    public int? Quantity { get; set; }
}