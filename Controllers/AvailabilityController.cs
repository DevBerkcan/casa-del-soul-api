using CasaDelSoul.Api.Data;
using CasaDelSoul.Api.Data.Entities;
using CasaDelSoul.Api.DTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CasaDelSoul.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AvailabilityController : ControllerBase
{
    private readonly CasaDelSoulDbContext _context;
    private readonly ILogger<AvailabilityController> _logger;

    public AvailabilityController(CasaDelSoulDbContext context, ILogger<AvailabilityController> logger)
    {
        _context = context;
        _logger = logger;
    }

    /// <summary>
    /// Get available time slots for an artist on a specific date
    /// </summary>
    /// <param name="artistId">Artist GUID</param>
    /// <param name="serviceId">Service GUID</param>
    /// <param name="date">Date in format YYYY-MM-DD</param>
    [HttpGet]
    public async Task<ActionResult<AvailabilityResponseDto>> GetAvailability(
        [FromQuery] Guid artistId,
        [FromQuery] Guid serviceId,
        [FromQuery] string date)
    {
        try
        {
            // Validate inputs
            if (artistId == Guid.Empty)
            {
                return BadRequest("Artist ID is required");
            }

            if (serviceId == Guid.Empty)
            {
                return BadRequest("Service ID is required");
            }

            if (!DateOnly.TryParse(date, out var requestedDate))
            {
                return BadRequest("Invalid date format. Use YYYY-MM-DD");
            }

            // Check if artist exists and is active
            var artist = await _context.Artists
                .Include(a => a.BusinessHours)
                .FirstOrDefaultAsync(a => a.Id == artistId && a.IsActive);

            if (artist == null)
            {
                return NotFound($"Artist with ID {artistId} not found or inactive");
            }

            // Check if service exists and is active
            var service = await _context.Services
                .FirstOrDefaultAsync(s => s.Id == serviceId && s.IsActive);

            if (service == null)
            {
                return NotFound($"Service with ID {serviceId} not found or inactive");
            }

            // Get day of week for requested date
            var dayOfWeek = requestedDate.DayOfWeek;

            // Get business hours for that day
            var businessHours = artist.BusinessHours
                .FirstOrDefault(bh => bh.DayOfWeek == dayOfWeek && bh.IsAvailable);

            if (businessHours == null)
            {
                // Artist not available on this day
                return Ok(new AvailabilityResponseDto(
                    date,
                    serviceId,
                    artistId,
                    artist.Name,
                    service.DurationMinutes,
                    new List<TimeSlotDto>()
                ));
            }

            // Get blocked time slots for that date
            var blockedSlots = await _context.BlockedTimeSlots
                .Where(b => b.BlockDate == requestedDate &&
                           (b.ArtistId == artistId || b.ArtistId == null))
                .ToListAsync();

            // Get existing bookings for that artist on that date
            var existingBookings = await _context.Bookings
                .Where(b => b.ArtistId == artistId &&
                           b.BookingDate == requestedDate &&
                           (b.Status == BookingStatus.Confirmed || b.Status == BookingStatus.Pending))
                .ToListAsync();

            // Generate time slots
            var availableSlots = new List<TimeSlotDto>();
            var bookingIntervalMinutes = 30; // Default booking interval

            // Try to get from settings
            var intervalSetting = await _context.Settings
                .FirstOrDefaultAsync(s => s.Key == "BOOKING_INTERVAL_MINUTES");
            if (intervalSetting != null && int.TryParse(intervalSetting.Value, out var interval))
            {
                bookingIntervalMinutes = interval;
            }

            var currentTime = businessHours.OpenTime;
            var endTime = businessHours.CloseTime;

            while (currentTime < endTime)
            {
                var slotEndTime = currentTime.Add(TimeSpan.FromMinutes(service.DurationMinutes));

                if (slotEndTime > endTime)
                {
                    break; // Slot would exceed business hours
                }

                // Check if slot conflicts with break time
                var isInBreak = businessHours.BreakStartTime.HasValue &&
                               businessHours.BreakEndTime.HasValue &&
                               (currentTime < businessHours.BreakEndTime.Value &&
                                slotEndTime > businessHours.BreakStartTime.Value);

                // Check if slot conflicts with blocked times
                var isBlocked = blockedSlots.Any(b =>
                    (currentTime < b.EndTime && slotEndTime > b.StartTime));

                // Check if slot conflicts with existing bookings
                var isBooked = existingBookings.Any(b =>
                    (currentTime < b.EndTime && slotEndTime > b.StartTime));

                var isAvailable = !isInBreak && !isBlocked && !isBooked;

                availableSlots.Add(new TimeSlotDto(
                    currentTime.ToString(@"hh\:mm"),
                    slotEndTime.ToString(@"hh\:mm"),
                    isAvailable
                ));

                currentTime = currentTime.Add(TimeSpan.FromMinutes(bookingIntervalMinutes));
            }

            var response = new AvailabilityResponseDto(
                date,
                serviceId,
                artistId,
                artist.Name,
                service.DurationMinutes,
                availableSlots
            );

            return Ok(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting availability for artist {ArtistId}, service {ServiceId}, date {Date}",
                artistId, serviceId, date);
            return StatusCode(500, "Error getting availability");
        }
    }
}
