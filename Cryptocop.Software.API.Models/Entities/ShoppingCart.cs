namespace Cryptocop.Software.API.Models.Entities
{
    public class ShoppingCart
    {
        public int Id { get; set; }

        // navigation properties
        // Each shopping cart belongs to one user
        public int UserId { get; set; } //FK
        public User User { get; set; } = null!;

        // Each shopping cart has 0 or many shopping cart items
        public ICollection<ShoppingCartItem> ShoppingCartItems { get; } = new List<ShoppingCartItem>();
    }
}