using System.ComponentModel.DataAnnotations;

namespace PensionBooking.Models;

public class Room
{
    public int Id { get; set; }
    public int Number { get; set; }
    public int Floor { get; set; }
    public int RoomTypeId { get; set; }
    public bool IsActive { get; set; } = true;
    public RoomType? RoomType { get; set; } = null!;
    public ICollection<Booking> Bookings { get; set; } = new List<Booking>();
}
