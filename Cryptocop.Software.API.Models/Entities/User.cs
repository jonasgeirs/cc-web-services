namespace Cryptocop.Software.API.Models.Entities
{
    public class User
    {
        public int Id { get; set; }
        public string FullName { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string HashedPassword { get; set; } = null!;

        // navigation properties
        // Each user has 0 or many addresses
        public ICollection<Address> Addresses { get; } = new List<Address>();

        // Each user has 0 or many payment cards
        public ICollection<PaymentCard> PaymentCards { get; } = new List<PaymentCard>();

        // Each user has 1 shooping cart
        public ShoppingCart? ShoppingCart { get; set; }

        // Each user has 0 or many orders
        public ICollection<Order> Orders { get; } = new List<Order>();
    }
}