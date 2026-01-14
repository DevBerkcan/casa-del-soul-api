namespace CasaDelSoul.Api.DTOs;

/// <summary>
/// Available time slots for a specific artist, service, and date
/// </summary>
public record AvailabilityResponseDto(
    string Date,
    Guid ServiceId,
    Guid ArtistId,  // NEW
    string ArtistName,  // NEW
    int ServiceDurationMinutes,
    List<TimeSlotDto> AvailableSlots
);

/// <summary>
/// Individual time slot
/// </summary>
public record TimeSlotDto(
    string StartTime,
    string EndTime,
    bool IsAvailable
);
