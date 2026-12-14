using System.ComponentModel.DataAnnotations;

namespace PensionBooking.Models;

public class Guest
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Email { get; set; }
    public string? Phone { get; set; }
    public DateTime RegisteredAt { get; set; }
    public ICollection<Booking> Bookings { get; set; } = new List<Booking>();
}
