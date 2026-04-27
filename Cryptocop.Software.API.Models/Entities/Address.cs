namespace Cryptocop.Software.API.Models.Entities
{
    public class Address
    {
        public int Id { get; set; }
        public string StreetName { get; set; } = null!;
        public string HouseNumber { get; set; } = null!;
        public string ZipCode { get; set; } = null!;
        public string Country { get; set; } = null!;
        public string City { get; set; } = null!;

        // navigation properties
        // Each address belongs to one user
        public int UserId { get; set; } //FK
        public User User { get; set; } = null!;
    }
}