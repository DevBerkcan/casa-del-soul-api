namespace CasaDelSoul.Api.Data.Entities;

/// <summary>
/// Represents a tattoo work image in an artist's portfolio
/// </summary>
public class PortfolioImage
{
    public Guid Id { get; set; } = Guid.NewGuid();

    /// <summary>
    /// The artist who created this work
    /// </summary>
    public Guid ArtistId { get; set; }

    /// <summary>
    /// URL to the image (stored in Cloudinary)
    /// </summary>
    public string ImageUrl { get; set; } = string.Empty;

    /// <summary>
    /// Optional caption/description of the tattoo
    /// </summary>
    public string? Caption { get; set; }

    /// <summary>
    /// Comma-separated tags (e.g. "portrait,realism,black-and-grey")
    /// </summary>
    public string? Tags { get; set; }

    /// <summary>
    /// Display order within artist's portfolio
    /// </summary>
    public int DisplayOrder { get; set; } = 0;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Navigation
    public Artist Artist { get; set; } = null!;
}
