namespace CasaDelSoul.Api.Data.Entities;

/// <summary>
/// Represents a customer-uploaded tattoo motif/design for their booking
/// </summary>
public class TattooMotifUpload
{
    public Guid Id { get; set; } = Guid.NewGuid();

    /// <summary>
    /// The booking this motif is for
    /// </summary>
    public Guid BookingId { get; set; }

    /// <summary>
    /// URL to the uploaded image (stored in Cloudinary)
    /// </summary>
    public string ImageUrl { get; set; } = string.Empty;

    /// <summary>
    /// Customer's notes about the desired tattoo
    /// </summary>
    public string? CustomerNotes { get; set; }

    /// <summary>
    /// Desired size (e.g. "10x15cm", "klein", "mittel", "groß")
    /// </summary>
    public string? Size { get; set; }

    /// <summary>
    /// Desired placement (e.g. "Oberarm", "Rücken", "Bein")
    /// </summary>
    public string? Placement { get; set; }

    public DateTime UploadedAt { get; set; } = DateTime.UtcNow;

    // Navigation
    public Booking Booking { get; set; } = null!;
}
