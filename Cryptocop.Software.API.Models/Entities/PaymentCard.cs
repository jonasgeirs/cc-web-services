namespace Cryptocop.Software.API.Models.Entities
{
    public class PaymentCard
    {
        public int Id { get; set; }
        public string CardholderName { get; set; } = null!;
        public string CardNumber { get; set; } = null!;
        public int Month { get; set; }
        public int Year { get; set; }

        // navigation properties
        // Each payment card belongs to one user
        public int UserId { get; set; } //FK
        public User User { get; set; } = null!;
    }
}