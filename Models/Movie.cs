using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace CinemaBooking2.Models
{
    [Index(nameof(Title),IsUnique = true)]
    public class Movie
    {
        [Key]
        public int Id { get; set; }
        [Required]

        public string Title { get; set; }
        [MaxLength(200)]
        public string Description { get; set; }
        [Required]
        [Range(1,int.MaxValue)]
        public int Duration { get; set; }
        [Range(0,10)]
        public decimal Rating { get; set; }
        [Required]
        public DateTime RelaseTime { get; set; }
        public ICollection<Screen> Screens { get; set; }
        public ICollection<Actor> Actors { get; set; }
    }
}
