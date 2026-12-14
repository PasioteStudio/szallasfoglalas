using System.ComponentModel.DataAnnotations;

namespace PensionBooking.Models;

public class Guest
{
    public int Id { get; set; }
    [Required]
    [StringLength(100, ErrorMessage = "Név maximum 100 karakter lehet!")]
    public string Name { get; set; }
    [Required]
    public string Email { get; set; }
    public string? Phone { get; set; }
    [Required]
    public DateTime RegisteredAt { get; set; }
    public ICollection<Booking> Bookings { get; set; } = new List<Booking>();
}
