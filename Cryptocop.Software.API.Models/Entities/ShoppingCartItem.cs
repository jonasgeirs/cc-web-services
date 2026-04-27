namespace Cryptocop.Software.API.Models.Entities
{
    public class ShoppingCartItem
    {
        public int Id { get; set; }
        public string ProductIdentifier { get; set; } = null!;
        public float Quantity { get; set; }
        public float UnitPrice { get; set; }

        // navigation properties
        // Each shopping cart item belongs to one shopping cart
        public int ShoppingCartId { get; set; } //FK
        public ShoppingCart ShoppingCart { get; set; } = null!;
    }
}