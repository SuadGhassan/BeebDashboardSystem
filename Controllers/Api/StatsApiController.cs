using DashboardSystem.Data;
using DashboardSystem.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DashboardSystem.Controllers.Api;

[ApiController]
[Authorize]
[Route("api/stats")]
public class StatsApiController : ControllerBase
{
    private readonly AppDbContext _db;

    public StatsApiController(AppDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<IActionResult> GetStats()
    {
        var totalUsers = await _db.Users.CountAsync();
        var maleCount = await _db.Users.CountAsync(u => u.Gender == Gender.Male);
        var femaleCount = await _db.Users.CountAsync(u => u.Gender == Gender.Female);

        return Ok(new
        {
            totalUsers,
            byGender = new
            {
                male = maleCount,
                female = femaleCount
            }
        });
    }
}
