using System.ComponentModel.DataAnnotations;

namespace CinemaBooking2.Models
{
    public class Actor
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string Name { get; set; }
        [Required]
        [Range(1,int.MaxValue)]
        public int Age { get; set; }
        [MaxLength(50)]
        public string Nationality { get; set; }
        public ICollection<Movie> Movies { get; set; }
    }
}
