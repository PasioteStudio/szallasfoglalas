using System.ComponentModel.DataAnnotations;
using PensionBooking.Enums;

namespace PensionBooking.DTOs;

public record RoomTypeDto(
    int Id,
    string Name,
    int Capacity,
    decimal PricePerNight,
    string? Description
);

public class RoomTypeCreateDto
{
    [
        Required(ErrorMessage = "Szobatípus neve kötelező!"),
        StringLength(50, ErrorMessage = "Szobatípus neve maximum 50 karakter lehet!")
    ]
    public string Name { get; set; } = "";

    [
        Required(ErrorMessage = "Szobabán elszállásolható személyek száma kötelező!"),
        Range(
            1,
            10,
            ErrorMessage = "Szobatípusban elszállásolható személyek száma 1 és 10 között lehet!"
        )
    ]
    public int Capacity { get; set; }

    [Required(ErrorMessage = "Szoba típusa kötelező!"), Range(typeof(decimal), "0.01", "999999999")]
    public decimal PricePerNight { get; set; }

    [StringLength(500)]
    public string? Description { get; set; }
}

public class RoomTypeUpdateDto : RoomTypeCreateDto { }

public record RoomDto(
    int Id,
    int Number,
    int Floor,
    int RoomTypeId,
    string RoomTypeName,
    int Capacity,
    decimal PricePerNight,
    bool IsActive
);

public class RoomCreateDto
{
    [Range(1, int.MaxValue)]
    public int Number { get; set; }

    [Required]
    public int Floor { get; set; }

    [Range(1, int.MaxValue)]
    public int RoomTypeId { get; set; }
    public bool IsActive { get; set; } = true;
}

public class RoomUpdateDto : RoomCreateDto { }

public record GuestDto(int Id, string Name, string Email, string? Phone, DateTime RegisteredAt);

public class GuestCreateDto
{
    [
        Required(ErrorMessage = "Név kötelező!"),
        StringLength(100, ErrorMessage = "Név maximum 100 karakter lehet!")
    ]
    public string Name { get; set; } = "";

    [Required(ErrorMessage = "Email kötelező!"), EmailAddress, StringLength(254)]
    public string Email { get; set; } = "";

    [Phone, StringLength(30)]
    public string? Phone { get; set; }
}

public class GuestUpdateDto : GuestCreateDto { }

public record BookingDto(
    int Id,
    int GuestId,
    string GuestName,
    int RoomId,
    int RoomNumber,
    DateTime CheckIn,
    DateTime CheckOut,
    int NumberOfGuests,
    BookingStatus Status,
    decimal TotalPrice,
    DateTime CreatedAt
);

public class BookingCreateDto
{
    [Range(1, int.MaxValue)]
    public int GuestId { get; set; }

    [Range(1, int.MaxValue)]
    public int RoomId { get; set; }
    public DateTime CheckIn { get; set; }
    public DateTime CheckOut { get; set; }

    [Range(1, 10)]
    public int NumberOfGuests { get; set; }
}

public class BookingUpdateDto : BookingCreateDto { }

public class ChangeBookingStatusDto
{
    public BookingStatus Status { get; set; }
}

public record ReviewDto(int Id, int BookingId, int Rating, string? Comment, DateTime CreatedAt);

public class ReviewCreateDto
{
    [Range(1, int.MaxValue)]
    public int BookingId { get; set; }

    [Range(1, 5, ErrorMessage = "Értékelés 1 és 5 között lehet!")]
    public int Rating { get; set; }

    [StringLength(2000)]
    public string? Comment { get; set; }
}

public record PagedResult<T>(IReadOnlyList<T> Items, int Page, int PageSize, int TotalCount);
