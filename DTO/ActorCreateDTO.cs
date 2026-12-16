using System.ComponentModel.DataAnnotations;

namespace CinemaBooking2.DTO
{
    public class ActorCreateDTO
    {
        [Required]
        public string Name { get; set; }
        [Required]
        [Range(1, int.MaxValue)]
        public int Age { get; set; }
        [MaxLength(50)]
        public string Nationality { get; set; }
        public ICollection<int>? MoviesIds { get; set; }
    }
}
