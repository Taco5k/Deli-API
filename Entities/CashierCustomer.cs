namespace Deli.Entities
{
    public class CashierCustomer : BaseEntity<Guid>
    {
        public string? FullName { get; set; }
        public string? phoneNumber { get; set; }
        public List<Order>? Orders { get; set; }
    }
}
