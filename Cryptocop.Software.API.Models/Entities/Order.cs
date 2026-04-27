namespace Cryptocop.Software.API.Models.Entities
{
    public class Order
    {
        public int Id { get; set; }
        public string Email { get; set; } = null!;
        public string FullName { get; set; } = null!;
        public string StreetName { get; set; } = null!;
        public string HouseNumber { get; set; } = null!;
        public string ZipCode { get; set; } = null!;
        public string Country { get; set; } = null!;
        public string City { get; set; } = null!;
        public string CardholderName { get; set; } = null!;
        public string MaskedCreditCard { get; set; } = null!;
        public DateTime OrderDate { get; set; }
        public float TotalPrice { get; set; }

        // navigation properties
        // Each order belongs to one user
        public int UserId { get; set; } //FK
        public User User { get; set; } = null!;

        // Each order has 0 or many order items
        public ICollection<OrderItem> OrderItems { get; } = new List<OrderItem>();
    }
}