using CasaDelSoul.Api.Data;
using CasaDelSoul.Api.DTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CasaDelSoul.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ArtistsController : ControllerBase
{
    private readonly CasaDelSoulDbContext _context;
    private readonly ILogger<ArtistsController> _logger;

    public ArtistsController(CasaDelSoulDbContext context, ILogger<ArtistsController> logger)
    {
        _context = context;
        _logger = logger;
    }

    /// <summary>
    /// Get all active artists with basic info
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<List<ArtistDto>>> GetArtists()
    {
        try
        {
            var artists = await _context.Artists
                .Where(a => a.IsActive)
                .OrderBy(a => a.DisplayOrder)
                .Select(a => new ArtistDto(
                    a.Id,
                    a.Name,
                    a.InstagramHandle,
                    a.Bio,
                    a.Specialties,
                    a.ProfileImageUrl,
                    a.IsChef,
                    a.PortfolioImages.Count
                ))
                .ToListAsync();

            return Ok(artists);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting artists");
            return StatusCode(500, "Error getting artists");
        }
    }

    /// <summary>
    /// Get detailed artist info including portfolio and business hours
    /// </summary>
    [HttpGet("{id}")]
    public async Task<ActionResult<ArtistDetailDto>> GetArtist(Guid id)
    {
        try
        {
            var artist = await _context.Artists
                .Include(a => a.PortfolioImages)
                .Include(a => a.BusinessHours)
                .FirstOrDefaultAsync(a => a.Id == id && a.IsActive);

            if (artist == null)
            {
                return NotFound($"Artist with ID {id} not found");
            }

            var portfolioImages = artist.PortfolioImages
                .OrderBy(p => p.DisplayOrder)
                .Select(p => new PortfolioImageDto(
                    p.Id,
                    p.ImageUrl,
                    p.Caption,
                    p.Tags
                ))
                .ToList();

            var businessHours = artist.BusinessHours
                .OrderBy(b => b.DayOfWeek)
                .Select(b => new ArtistBusinessHoursDto(
                    b.Id,
                    b.DayName,
                    b.OpenTime.ToString(@"hh\:mm"),
                    b.CloseTime.ToString(@"hh\:mm"),
                    b.IsAvailable
                ))
                .ToList();

            var artistDetail = new ArtistDetailDto(
                artist.Id,
                artist.Name,
                artist.InstagramHandle,
                artist.Bio,
                artist.Specialties,
                artist.ProfileImageUrl,
                artist.IsChef,
                portfolioImages,
                businessHours
            );

            return Ok(artistDetail);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting artist {ArtistId}", id);
            return StatusCode(500, "Error getting artist details");
        }
    }
}
