using CasaDelSoul.Api.Data;
using CasaDelSoul.Api.DTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CasaDelSoul.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ServicesController : ControllerBase
{
    private readonly CasaDelSoulDbContext _context;
    private readonly ILogger<ServicesController> _logger;

    public ServicesController(CasaDelSoulDbContext context, ILogger<ServicesController> logger)
    {
        _context = context;
        _logger = logger;
    }

    /// <summary>
    /// Get all active services
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<List<ServiceDto>>> GetServices()
    {
        try
        {
            var services = await _context.Services
                .Where(s => s.IsActive)
                .OrderBy(s => s.DisplayOrder)
                .Select(s => new ServiceDto(
                    s.Id,
                    s.Name,
                    s.Description,
                    s.DurationMinutes,
                    s.MinPrice,
                    s.MaxPrice,
                    s.RequiresConsultation
                ))
                .ToListAsync();

            return Ok(services);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting services");
            return StatusCode(500, new { error = "Error getting services" });
        }
    }

    /// <summary>
    /// Get service by ID
    /// </summary>
    [HttpGet("{id}")]
    public async Task<ActionResult<ServiceDto>> GetService(Guid id)
    {
        try
        {
            var service = await _context.Services
                .FirstOrDefaultAsync(s => s.Id == id && s.IsActive);

            if (service == null)
            {
                return NotFound(new { error = $"Service with ID {id} not found" });
            }

            var serviceDto = new ServiceDto(
                service.Id,
                service.Name,
                service.Description,
                service.DurationMinutes,
                service.MinPrice,
                service.MaxPrice,
                service.RequiresConsultation
            );

            return Ok(serviceDto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting service {ServiceId}", id);
            return StatusCode(500, new { error = "Error getting service" });
        }
    }
}
