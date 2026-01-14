namespace CasaDelSoul.Api.Data.Entities;

/// <summary>
/// Represents a blocked time slot (vacation, break, etc.)
/// Can be artist-specific or studio-wide
/// </summary>
public class BlockedTimeSlot
{
    public Guid Id { get; set; } = Guid.NewGuid();

    /// <summary>
    /// NEW: Optional artist ID - if null, applies to entire studio
    /// If set, only blocks this specific artist's calendar
    /// </summary>
    public Guid? ArtistId { get; set; }

    public DateOnly BlockDate { get; set; }
    public TimeOnly StartTime { get; set; }
    public TimeOnly EndTime { get; set; }
    public string? Reason { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Navigation
    public Artist? Artist { get; set; }  // NEW - null means studio-wide block
}
