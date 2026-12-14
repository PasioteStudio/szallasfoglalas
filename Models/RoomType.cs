using System.ComponentModel.DataAnnotations;

namespace PensionBooking.Models;

public class RoomType
{
    public int Id { get; set; }
    
    [Required]
    [StringLength(50, ErrorMessage = "Szoba neve maximum 50 karakter lehet!")]
    public string Name { get; set; }
    
    [Required]
    [Range(1,10)]
    public int Capacity { get; set; }

    [Required]
    public decimal PricePerNight { get; set; }
    public string? Description { get; set; }
    public ICollection<Room> Rooms { get; set; } = new List<Room>();
}
