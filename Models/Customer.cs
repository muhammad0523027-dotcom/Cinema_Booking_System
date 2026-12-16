using System.ComponentModel.DataAnnotations;

namespace CinemaBooking2.Models
{
    public class Customer
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string Name { get; set; }
        [Required]
        [EmailAddress]  
        public string Email { get; set; }
        [Phone]
        public string Phone { get; set; }
        public ICollection<Booking> Bookings { get; set; }
        public CustomerProfile Profile { get; set; }
    }
}
