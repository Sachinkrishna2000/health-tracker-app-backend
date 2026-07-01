using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class HealthController : ControllerBase
{
    private readonly AppDbContext _context;

    public HealthController(AppDbContext context)
    {
        _context = context;
    }

    private int GetUserId()
    {
        return int.Parse(User.FindFirst(ClaimTypes.NameIdentifier).Value);
    }

    [HttpPost]
    public async Task<IActionResult> AddOrUpdate(HealthDto dto)
    {
        var userId = GetUserId();

        if (string.IsNullOrEmpty(dto.BloodPressure) &&
            string.IsNullOrEmpty(dto.Weight) &&
            string.IsNullOrEmpty(dto.HeartRate) &&
            string.IsNullOrEmpty(dto.SugarLevel))
        {
            return BadRequest("At least one value required");
        }

        var existing = await _context.HealthRecords
            .FirstOrDefaultAsync(x =>
                x.UserId == userId &&
                x.Date.Date == dto.Date.Date);

        if (existing != null)
        {
            
            existing.BloodPressure = dto.BloodPressure;
            existing.Weight = dto.Weight;
            existing.HeartRate = dto.HeartRate;
            existing.SugarLevel = dto.SugarLevel;

            await _context.SaveChangesAsync();
            return Ok(existing);
        }

        var record = new HealthRecord
        {
            UserId = userId,
            Date = dto.Date,
            BloodPressure = dto.BloodPressure,
            Weight = dto.Weight,
            HeartRate = dto.HeartRate,
            SugarLevel = dto.SugarLevel
        };

        _context.HealthRecords.Add(record);
        await _context.SaveChangesAsync();

        return Ok(record);
    }

    [HttpGet]
    public async Task<IActionResult> Get(DateTime? date)
    {
        var userId = GetUserId();

        var query = _context.HealthRecords
            .Where(x => x.UserId == userId);

        if (date.HasValue)
        {
            query = query.Where(x => x.Date.Date == date.Value.Date);
        }

        var data = await query
            .OrderByDescending(x => x.Date)
            .ToListAsync();

        return Ok(data);
    }
}