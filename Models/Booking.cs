using System.ComponentModel.DataAnnotations;
using PensionBooking.Enums;

namespace PensionBooking.Models;

public class Booking
{
    public int Id { get; set; }
    public int GuestId { get; set; }
    public int RoomId { get; set; }
    public DateTime CheckIn { get; set; }
    public DateTime CheckOut { get; set; }
    public int NumberOfGuests { get; set; }
    public BookingStatus Status { get; set; }
    public decimal TotalPrice { get; set; }
    public DateTime CreatedAt { get; set; }
    public Guest? Guest { get; set; }
    public Room? Room { get; set; }
    public Review? Review { get; set; }
}
