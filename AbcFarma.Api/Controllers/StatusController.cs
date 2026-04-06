using System.Threading.Tasks;
using AbcFarma.Domain.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace AbcFarma.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class StatusController : ControllerBase
{
    private readonly ISyncLogRepository _logs;
    public StatusController(ISyncLogRepository logs) => _logs = logs;

    [HttpGet]
    public async Task<IActionResult> Get()
    {
        var logs = await _logs.GetRecentAsync(10);
        return Ok(logs);
    }
}