using System.ComponentModel.DataAnnotations;

namespace PensionBooking.Models;

public class Review
{
    public int Id { get; set; }
    [Required]
    public int BookingId { get; set; }
    [Required]
    [Range(1,5,ErrorMessage = "Értékelés 1 és 5 között lehet!")]
    public int Rating { get; set; }
    public string? Comment { get; set; }
    [Required]
    public DateTime CreatedAt { get; set; }
    public Booking? Booking { get; set; }
}
