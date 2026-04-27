namespace Cryptocop.Software.API.Models.Entities
{
    public class OrderItem
    {
        public int Id { get; set; }
        public string ProductIdentifier { get; set; } = null!;
        public float Quantity { get; set; }
        public float UnitPrice { get; set; }
        public float TotalPrice { get; set; }

        // navigation properties
        // Each order item belongs to one order
        public int OrderId { get; set; } //FK
        public Order Order { get; set; } = null!;
    }
}