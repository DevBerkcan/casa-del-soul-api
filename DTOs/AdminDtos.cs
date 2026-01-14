namespace CasaDelSoul.Api.DTOs;

/// <summary>
/// Dashboard overview with key metrics
/// </summary>
public record DashboardOverviewDto(
    int TodayBookings,
    int PendingBookings,
    int TotalCustomers,
    decimal MonthRevenue,
    List<RecentBookingDto> RecentBookings
);

public record RecentBookingDto(
    Guid Id,
    string BookingNumber,
    string CustomerName,
    string ServiceName,
    string ArtistName,
    string BookingDate,
    string Status
);

/// <summary>
/// Dashboard statistics
/// </summary>
public record DashboardStatisticsDto(
    int TotalBookings,
    int CompletedBookings,
    int CancelledBookings,
    decimal TotalRevenue,
    Dictionary<string, int> BookingsByMonth
);

/// <summary>
/// Filter for booking list
/// </summary>
public record BookingFilterDto(
    string? Status = null,
    string? StartDate = null,
    string? EndDate = null,
    Guid? ArtistId = null,
    string? SearchTerm = null,
    int Page = 1,
    int PageSize = 20
);

/// <summary>
/// Paged response wrapper
/// </summary>
public record PagedResponseDto<T>(
    List<T> Items,
    int TotalCount,
    int Page,
    int PageSize,
    int TotalPages
);

/// <summary>
/// Booking list item for admin view
/// </summary>
public record BookingListItemDto(
    Guid Id,
    string BookingNumber,
    string CustomerName,
    string CustomerEmail,
    string ServiceName,
    string ArtistName,
    string BookingDate,
    string StartTime,
    string Status,
    DateTime CreatedAt
);

/// <summary>
/// Update booking status
/// </summary>
public record UpdateBookingStatusDto(
    string Status,
    string? AdminNotes = null
);

/// <summary>
/// Tracking statistics
/// </summary>
public record TrackingStatisticsDto(
    Dictionary<string, int> SourceBreakdown,
    Dictionary<string, int> MediumBreakdown,
    Dictionary<string, int> CampaignBreakdown,
    int TotalTrackedBookings
);

/// <summary>
/// Blocked time slot information
/// </summary>
public record BlockedTimeSlotDto(
    Guid Id,
    string Date,
    string StartTime,
    string EndTime,
    string? Reason,
    Guid? ArtistId,
    string? ArtistName
);

/// <summary>
/// Create blocked time slot
/// </summary>
public record CreateBlockedSlotDto(
    string Date,
    string StartTime,
    string EndTime,
    string? Reason = null,
    Guid? ArtistId = null
);
