using MediatR;
using Microsoft.AspNetCore.Mvc;
using Mawidy.Application.DTOs.Courts;
using Mawidy.Application.Features.Courts.Queries;
using Mawidy.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Mawidy.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CourtsController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly AppDbContext _context;

    public CourtsController(IMediator mediator, AppDbContext context)
    {
        _mediator = mediator;
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<List<CourtDto>>> GetCourts([FromQuery] string? filterType, [FromQuery] string? searchQuery)
    {
        var result = await _mediator.Send(new GetCourtsQuery(filterType, searchQuery));
        return Ok(result);
    }

    [HttpGet("stats")]
    public async Task<ActionResult<CourtStatisticsDto>> GetStats([FromQuery] Guid? courtId)
    {
        var result = await _mediator.Send(new GetCourtStatisticsQuery(courtId));
        return Ok(result);
    }

    [HttpGet("{courtId}/queue")]
    public async Task<ActionResult<LiveQueueDto>> GetLiveQueue(Guid courtId)
    {
        var result = await _mediator.Send(new GetLiveQueueQuery(courtId));
        return Ok(result);
    }

    [HttpGet("{courtId}/departments")]
    public async Task<ActionResult<List<object>>> GetDepartments(Guid courtId)
    {
        var departments = await _context.CourtDepartments
            .Where(d => d.CourtId == courtId && !d.IsDeleted)
            .Select(d => new { d.Id, d.Name })
            .ToListAsync();
        return Ok(departments);
    }

    [HttpGet("services")]
    public async Task<ActionResult<List<object>>> GetServices()
    {
        var services = await _context.CourtServices
            .Where(s => !s.IsDeleted)
            .Select(s => new { s.Id, s.Name, s.Description })
            .ToListAsync();
        return Ok(services);
    }
}
