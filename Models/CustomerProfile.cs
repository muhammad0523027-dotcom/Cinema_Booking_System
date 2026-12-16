using Microsoft.EntityFrameworkCore.Metadata.Conventions;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CinemaBooking2.Models
{
    public class CustomerProfile
    {
        [Key]
        public int Id { get; set; }
        [Required]
        [MaxLength(100)]
        public string Address { get; set; }
        public DateTime DateofBirth { get; set; }
        public int CustomerId { get; set; }
        [ForeignKey("CustomerId")]
        public Customer Customer { get; set; }
    }
}
