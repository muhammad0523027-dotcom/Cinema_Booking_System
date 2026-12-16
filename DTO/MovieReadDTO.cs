using CinemaBooking2.Models;
using System.ComponentModel.DataAnnotations;

namespace CinemaBooking2.DTO
{
    public class MovieReadDTO
    {
        [Key]
        public int Id { get; set; }
        [Required]

        public string Title { get; set; }
        [MaxLength(200)]
        public string Description { get; set; }
        [Required]
        [Range(1, int.MaxValue)]
        public int Duration { get; set; }
        [Range(0, 10)]
        public decimal Rating { get; set; }
        [Required]
        public DateTime RelaseTime { get; set; }
        public ICollection<ScreenReadDTO>? Screens { get; set; }
        public ICollection<ActorsReadDTO>? Actors { get; set; }
    }
}
