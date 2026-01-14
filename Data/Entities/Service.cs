namespace CasaDelSoul.Api.Data.Entities;

/// <summary>
/// Represents a tattoo service/consultation offering
/// Tattoo services are typically consultation-based with price ranges
/// </summary>
public class Service
{
    public Guid Id { get; set; } = Guid.NewGuid();

    /// <summary>
    /// Service name (e.g. "Individuelles Beratungsgespräch")
    /// </summary>
    public string Name { get; set; } = string.Empty;

    public string? Description { get; set; }

    /// <summary>
    /// Duration of consultation/session in minutes
    /// </summary>
    public int DurationMinutes { get; set; }

    /// <summary>
    /// NEW: Minimum price (starting from)
    /// </summary>
    public decimal? MinPrice { get; set; }

    /// <summary>
    /// NEW: Maximum price (price range)
    /// </summary>
    public decimal? MaxPrice { get; set; }

    /// <summary>
    /// NEW: Whether this service requires a consultation before final booking
    /// </summary>
    public bool RequiresConsultation { get; set; } = true;

    public bool IsActive { get; set; } = true;
    public int DisplayOrder { get; set; } = 0;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    // Navigation properties
    public ICollection<Booking> Bookings { get; set; } = new List<Booking>();
}
