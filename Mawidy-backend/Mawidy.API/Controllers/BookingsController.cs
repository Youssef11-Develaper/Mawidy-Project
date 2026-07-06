using MediatR;
using Microsoft.AspNetCore.Mvc;
using Mawidy.Application.DTOs.Courts;
using Mawidy.Application.Features.Courts.Queries;
using Mawidy.Application.Features.Courts.Commands;
using Mawidy.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;

namespace Mawidy.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BookingsController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly AppDbContext _context;

    public BookingsController(IMediator mediator, AppDbContext context)
    {
        _mediator = mediator;
        _context = context;
    }

    [HttpGet("slots")]
    public async Task<ActionResult<List<TimeSpan>>> GetAvailableSlots([FromQuery] Guid courtId, [FromQuery] Guid departmentId, [FromQuery] DateTime date)
    {
        var result = await _mediator.Send(new GetAvailableTimeSlotsQuery(courtId, departmentId, date));
        return Ok(result);
    }

    [HttpPost]
    public async Task<ActionResult<BookingResultDto>> CreateBooking([FromBody] CreateBookingCommand command)
    {
        var result = await _mediator.Send(command);
        return Ok(result);
    }

    [HttpGet]
    [Authorize]
    public async Task<ActionResult<List<BookingResultDto>>> GetMyBookings()
    {
        var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(userIdStr))
            return Unauthorized();

        var user = await _context.Users.FindAsync(userIdStr);
        var phone = user?.PhoneNumber;

        Guid? userGuid = Guid.TryParse(userIdStr, out var parsedGuid) ? parsedGuid : null;

        var query = _context.Bookings
            .Include(b => b.Court)
            .Include(b => b.Service)
            .AsQueryable();

        if (userGuid.HasValue)
        {
            if (!string.IsNullOrEmpty(phone))
            {
                query = query.Where(b => b.UserId == userGuid.Value || b.PhoneNumber == phone);
            }
            else
            {
                query = query.Where(b => b.UserId == userGuid.Value);
            }
        }
        else if (!string.IsNullOrEmpty(phone))
        {
            query = query.Where(b => b.PhoneNumber == phone);
        }
        else
        {
            return Ok(new List<BookingResultDto>());
        }

        var bookings = await query
            .OrderByDescending(b => b.BookingDate)
            .ToListAsync();

        var result = bookings.Select(b => new BookingResultDto
        {
            BookingId = b.Id,
            QrCode = b.QrCode,
            QueueNumber = b.QueueNumber,
            DateString = b.BookingDate.ToString("yyyy-MM-dd"),
            TimeString = b.TimeSlot.ToString(@"hh\:mm"),
            CourtName = b.Court?.Name ?? "المحكمة المحددة",
            ServiceName = b.Service?.Name ?? "الخدمة المحددة"
        }).ToList();

        return Ok(result);
    }
}
