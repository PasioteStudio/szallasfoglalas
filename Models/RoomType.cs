using System.ComponentModel.DataAnnotations;

namespace PensionBooking.Models;

public class RoomType
{
    public int Id { get; set; }
    public string Name { get; set; }
    public int Capacity { get; set; }
    public decimal PricePerNight { get; set; }
    public string? Description { get; set; }
    public ICollection<Room> Rooms { get; set; } = new List<Room>();
}
