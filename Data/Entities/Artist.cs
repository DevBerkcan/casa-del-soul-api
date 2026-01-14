namespace CasaDelSoul.Api.Data.Entities;

/// <summary>
/// Represents a tattoo artist working at Casa del Soul Studio
/// </summary>
public class Artist
{
    public Guid Id { get; set; } = Guid.NewGuid();

    /// <summary>
    /// Artist's display name
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Instagram handle (e.g. @babygirldesign)
    /// </summary>
    public string InstagramHandle { get; set; } = string.Empty;

    /// <summary>
    /// Artist biography (2-3 sentences)
    /// </summary>
    public string? Bio { get; set; }

    /// <summary>
    /// Comma-separated specialties (e.g. "Watercolor, Abstract, Floral")
    /// </summary>
    public string? Specialties { get; set; }

    /// <summary>
    /// URL to profile image (stored in Cloudinary)
    /// </summary>
    public string? ProfileImageUrl { get; set; }

    /// <summary>
    /// Whether artist is currently accepting bookings
    /// </summary>
    public bool IsActive { get; set; } = true;

    /// <summary>
    /// Display order (lower number = shown first)
    /// </summary>
    public int DisplayOrder { get; set; } = 0;

    /// <summary>
    /// Whether this artist is the chef/owner (@meraki.tattooo)
    /// </summary>
    public bool IsChef { get; set; } = false;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    // Navigation properties
    public ICollection<PortfolioImage> PortfolioImages { get; set; } = new List<PortfolioImage>();
    public ICollection<ArtistBusinessHours> BusinessHours { get; set; } = new List<ArtistBusinessHours>();
    public ICollection<Booking> Bookings { get; set; } = new List<Booking>();
    public ICollection<BlockedTimeSlot> BlockedTimeSlots { get; set; } = new List<BlockedTimeSlot>();
}
