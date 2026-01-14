namespace CasaDelSoul.Api.DTOs;

/// <summary>
/// Basic artist information for list views
/// </summary>
public record ArtistDto(
    Guid Id,
    string Name,
    string InstagramHandle,
    string? Bio,
    string? Specialties,
    string? ProfileImageUrl,
    bool IsChef,
    int PortfolioImageCount
);

/// <summary>
/// Detailed artist information including portfolio and business hours
/// </summary>
public record ArtistDetailDto(
    Guid Id,
    string Name,
    string InstagramHandle,
    string? Bio,
    string? Specialties,
    string? ProfileImageUrl,
    bool IsChef,
    List<PortfolioImageDto> PortfolioImages,
    List<ArtistBusinessHoursDto> BusinessHours
);

/// <summary>
/// Portfolio image information
/// </summary>
public record PortfolioImageDto(
    Guid Id,
    string ImageUrl,
    string? Caption,
    string? Tags
);

/// <summary>
/// Artist working hours for a specific day
/// </summary>
public record ArtistBusinessHoursDto(
    Guid Id,
    string DayOfWeek,
    string OpenTime,
    string CloseTime,
    bool IsAvailable
);

/// <summary>
/// Request to create/update artist
/// </summary>
public record CreateArtistDto(
    string Name,
    string InstagramHandle,
    string? Bio,
    string? Specialties,
    bool IsActive = true
);
