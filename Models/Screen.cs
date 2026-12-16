using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Conventions;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CinemaBooking2.Models
{
    [Index(nameof(ScreenNumber),IsUnique = true)]
    public class Screen
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public int ScreenNumber { get; set; }
        [Required]
        [Range(1,int.MaxValue)]
        public int Capacity { get; set; }
        public int MovieId { get; set; }
        [ForeignKey("MovieId")]
        public Movie Movie { get; set; }
        public ICollection<Booking> Bookings { get; set; }
    }
}
