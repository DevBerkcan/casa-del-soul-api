namespace CasaDelSoul.Api.DTOs;

/// <summary>
/// Response after successful motif upload
/// </summary>
public record MotifUploadResponseDto(
    Guid Id,
    Guid BookingId,
    string ImageUrl,
    DateTime UploadedAt
);

/// <summary>
/// Tattoo motif upload information
/// </summary>
public record TattooMotifUploadDto(
    Guid Id,
    string ImageUrl,
    string? CustomerNotes,
    string? Size,
    string? Placement,
    DateTime UploadedAt
);
