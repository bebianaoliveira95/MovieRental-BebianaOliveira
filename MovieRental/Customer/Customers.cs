using System.ComponentModel.DataAnnotations;

namespace MovieRental.Customer
{
    public class Customers
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; }

        [EmailAddress]
        public string? Email { get; set; }

        [Phone]
        public string? PhoneNumber { get; set; }

        public ICollection<Rental.Rental> Rentals { get; set; } = new List<Rental.Rental>();
    }
}
