using System.ComponentModel.DataAnnotations;

namespace PensionBooking.Models;

public class Room
{
    public int Id { get; set; }
    [Required]
    public int Number { get; set; }
    [Required]
    public int Floor { get; set; }
    [Required]
    public int RoomTypeId { get; set; }
    [Required]
    public bool IsActive { get; set; } = true;
    public RoomType? RoomType { get; set; } = null!;
    public ICollection<Booking> Bookings { get; set; } = new List<Booking>();
}
