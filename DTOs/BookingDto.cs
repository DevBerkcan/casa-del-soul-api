namespace CasaDelSoul.Api.DTOs;

/// <summary>
/// Request to create a new booking
/// </summary>
public record CreateBookingDto(
    Guid ServiceId,
    Guid ArtistId,  // NEW: Required artist selection
    string BookingDate,
    string StartTime,
    CustomerInfoDto Customer,
    string? CustomerNotes = null,

    // Tracking parameters
    string? ReferrerUrl = null,
    string? UtmSource = null,
    string? UtmMedium = null,
    string? UtmCampaign = null,
    string? UtmContent = null,
    string? UtmTerm = null
);

/// <summary>
/// Customer information for booking
/// </summary>
public record CustomerInfoDto(
    string FirstName,
    string LastName,
    string Email,
    string Phone
);

/// <summary>
/// Booking response after successful creation
/// </summary>
public record BookingResponseDto(
    Guid Id,
    string BookingNumber,
    string BookingDate,
    string StartTime,
    string ServiceName,
    string ArtistName,  // NEW
    string ArtistInstagram,  // NEW
    decimal? EstimatedPrice,
    string Status
);

/// <summary>
/// Detailed booking information
/// </summary>
public record BookingDetailDto(
    Guid Id,
    string BookingNumber,
    string BookingDate,
    string StartTime,
    string EndTime,
    string Status,
    ServiceDto Service,
    ArtistDto Artist,  // NEW
    CustomerDto Customer,
    TattooMotifUploadDto? MotifUpload,  // NEW
    string? CustomerNotes,
    string? AdminNotes,
    DateTime CreatedAt
);

/// <summary>
/// Customer information in booking
/// </summary>
public record CustomerDto(
    string FirstName,
    string LastName,
    string Email,
    string Phone
);

/// <summary>
/// Service information
/// </summary>
public record ServiceDto(
    Guid Id,
    string Name,
    string? Description,
    int DurationMinutes,
    decimal? MinPrice,
    decimal? MaxPrice,
    bool RequiresConsultation
);

/// <summary>
/// Booking details used in responses
/// </summary>
public record BookingDetailsDto(
    Guid ServiceId,
    string ServiceName,
    string BookingDate,
    string StartTime,
    string EndTime,
    decimal? Price
);

/// <summary>
/// Request to cancel a booking
/// </summary>
public record CancelBookingDto(
    string Reason,
    bool NotifyCustomer = true
);

/// <summary>
/// Response after cancelling a booking
/// </summary>
public record CancelBookingResponseDto(
    bool Success,
    string Message,
    bool EmailSent
);
