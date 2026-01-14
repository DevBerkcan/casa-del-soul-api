namespace CasaDelSoul.Api.Data.Entities;

/// <summary>
/// Represents working hours for a specific artist on a specific day of week
/// Each artist has their own schedule
/// </summary>
public class ArtistBusinessHours
{
    public Guid Id { get; set; } = Guid.NewGuid();

    /// <summary>
    /// The artist these hours apply to
    /// </summary>
    public Guid ArtistId { get; set; }

    /// <summary>
    /// Day of week (0=Sunday, 1=Monday, ..., 6=Saturday)
    /// </summary>
    public DayOfWeek DayOfWeek { get; set; }

    /// <summary>
    /// Opening time for this day
    /// </summary>
    public TimeOnly OpenTime { get; set; }

    /// <summary>
    /// Closing time for this day
    /// </summary>
    public TimeOnly CloseTime { get; set; }

    /// <summary>
    /// Whether artist is available on this day
    /// </summary>
    public bool IsAvailable { get; set; } = true;

    /// <summary>
    /// Optional break start time
    /// </summary>
    public TimeOnly? BreakStartTime { get; set; }

    /// <summary>
    /// Optional break end time
    /// </summary>
    public TimeOnly? BreakEndTime { get; set; }

    // Navigation
    public Artist Artist { get; set; } = null!;

    // Computed property for display
    public string DayName => DayOfWeek switch
    {
        DayOfWeek.Monday => "Montag",
        DayOfWeek.Tuesday => "Dienstag",
        DayOfWeek.Wednesday => "Mittwoch",
        DayOfWeek.Thursday => "Donnerstag",
        DayOfWeek.Friday => "Freitag",
        DayOfWeek.Saturday => "Samstag",
        DayOfWeek.Sunday => "Sonntag",
        _ => DayOfWeek.ToString()
    };
}
