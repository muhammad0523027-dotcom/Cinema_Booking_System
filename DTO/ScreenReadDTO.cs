using System.ComponentModel.DataAnnotations;

namespace CinemaBooking2.DTO
{
    public class ScreenReadDTO
    {
        public int Id { get; set; }
        [Required]
        public int ScreenNumber { get; set; }
        [Required]
        [Range(1, int.MaxValue)]
        public int Capacity { get; set; }
        public int? MovieId { get; set; }
        [Required]
        public string MovieName { get; set; }
        [MaxLength(200)]
        public string DescriptionMovie { get; set; }
        [Required]
        [Range(1, int.MaxValue)]
        public int Duration { get; set; }
        [Range(0, 10)]
        public decimal RatingMovie { get; set; }
    }
}
